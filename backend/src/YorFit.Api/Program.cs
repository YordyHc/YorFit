using System.Text.Json.Serialization;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using YorFit.Api.BackgroundServices;
using YorFit.Api.Security;
using YorFit.Application.Contracts;
using YorFit.Infrastructure;
using YorFit.Application;
using YorFit.Api.Middlewares;
using YorFit.Domain.Entities;

var seedDataRequested = args.Any(argument =>
    string.Equals(argument, "--seed-data", StringComparison.OrdinalIgnoreCase));
var builderArguments = args
    .Where(argument => !string.Equals(argument, "--seed-data", StringComparison.OrdinalIgnoreCase))
    .ToArray();
var builder = WebApplication.CreateBuilder(builderArguments);

builder.Services.AddSingleton<IPasswordHasher<string>, PasswordHasher<string>>();

if (!seedDataRequested)
{
    builder.Services.AddHostedService<MembershipExpirationBackgroundService>();
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddOpenApi();

    var jwtSigningKey = builder.Configuration["Authentication:Jwt:SigningKey"];
    if (string.IsNullOrWhiteSpace(jwtSigningKey) || Encoding.UTF8.GetByteCount(jwtSigningKey) < 32)
    {
        throw new InvalidOperationException(
            "Configure Authentication:Jwt:SigningKey with at least 32 bytes before starting the API.");
    }

    var jwtIssuer = builder.Configuration["Authentication:Jwt:Issuer"] ?? "YorFit";
    var jwtAudience = builder.Configuration["Authentication:Jwt:Audience"] ?? "YorFit.Client";
    var jwtKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey));

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = jwtKey,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var tokenId = context.Principal?
                        .FindFirst(JwtTokenService.TokenIdClaimType)?.Value;
                    if (string.IsNullOrWhiteSpace(tokenId))
                    {
                        context.Fail("El token no contiene un identificador válido.");
                        return;
                    }

                    var revocations = context.HttpContext.RequestServices
                        .GetRequiredService<ITokenRevocationRepository>();
                    if (await revocations.IsRevokedAsync(tokenId))
                    {
                        context.Fail("El token ya fue revocado.");
                        return;
                    }

                    if (context.Principal?.IsInRole(RoleNames.Socio) == true)
                    {
                        var userIdValue = context.Principal
                            .FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        if (!Guid.TryParse(userIdValue, out var userId))
                        {
                            context.Fail("El token no identifica un usuario válido.");
                            return;
                        }

                        var services = context.HttpContext.RequestServices;
                        var users = services.GetRequiredService<IUserRepository>();
                        var user = await users.ObtenerPorId(userId);
                        if (user is null || !user.Estado)
                        {
                            context.Fail("El usuario no está habilitado.");
                            return;
                        }

                        var memberships = services.GetRequiredService<IMembershipRepository>();
                        if (!await memberships.TieneMembresiaVigentePorPersona(
                                user.IdPersona,
                                DateTimeOffset.UtcNow,
                                context.HttpContext.RequestAborted))
                        {
                            context.Fail("El socio no tiene una membresía vigente.");
                        }
                    }
                }
            };
        });

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });
    builder.Services.AddSingleton(new JwtTokenService(jwtIssuer, jwtAudience, jwtKey));
}

builder.Services.AgregaInfraestructura(builder.Configuration).AgregarAplicacion();

var app = builder.Build();

if (seedDataRequested)
{
    await using (var scope = app.Services.CreateAsyncScope())
    {
        await RoleSeeder.SeedRolesAsync(
            scope.ServiceProvider.GetRequiredService<IRoleRepository>());
    }

    await app.SeedBootstrapAdminAsync();
    return;
}

app.UseMiddleware<ApiResponseEnvelopeMiddleware>();
app.UseManejadorExcepciones();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }