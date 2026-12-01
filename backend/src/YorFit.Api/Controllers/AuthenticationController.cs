using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YorFit.Api.DTOs.Authentication;
using YorFit.Api.Security;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthenticationController(
    IUserRepository users,
    IRoleRepository roles,
    IMembershipRepository memberships,
    IPasswordHasher<string> passwordHasher,
    JwtTokenService tokenService) : ControllerBase
{
    private static readonly string DummyPasswordHash =
        new PasswordHasher<string>().HashPassword(string.Empty, Guid.NewGuid().ToString());

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDTO>> Login(
        [FromBody] LoginRequestDTO request,
        CancellationToken cancellationToken)
    {
        var user = await users.ObtenerPorEmail(request.Email);
        var hash = user?.PasswordHash ?? DummyPasswordHash;
        var verification = VerificarPassword(request.Email, request.Password, hash);

        if (user is null ||
            !user.Estado ||
            verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        var role = await roles.ObtenerPorId(user.IdRol);
        if (role is null || !role.Estado)
            return Unauthorized(new { message = "Credenciales inválidas." });

        if (role.Nombre == RoleNames.Socio &&
            !await memberships.TieneMembresiaVigentePorPersona(
                user.IdPersona,
                DateTimeOffset.UtcNow,
                cancellationToken))
        {
            return Unauthorized(new { message = "Credenciales inválidas." });
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.ActualizarPasswordHash(
                passwordHasher.HashPassword(request.Email, request.Password),
                user.RequiereCambioPassword);
            await users.Actualizar(user);
        }

        var (token, expiresAt) = tokenService.CreateToken(user, role);
        return Ok(new LoginResponseDTO(token, "Bearer", expiresAt, role.Nombre));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromServices] ITokenRevocationRepository tokenRevocations)
    {
        var tokenId = User.FindFirst(JwtTokenService.TokenIdClaimType)?.Value;
        var expiresAtClaim = User.FindFirst(JwtTokenService.TokenExpiresAtClaimType)?.Value;

        if (string.IsNullOrWhiteSpace(tokenId) ||
            !long.TryParse(
                expiresAtClaim,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var expiresAtUnix))
        {
            return Unauthorized();
        }

        await tokenRevocations.RevokeAsync(
            tokenId,
            DateTimeOffset.FromUnixTimeSeconds(expiresAtUnix));
        return NoContent();
    }

    private PasswordVerificationResult VerificarPassword(string email, string password, string hash)
    {
        try
        {
            return passwordHasher.VerifyHashedPassword(email, hash, password);
        }
        catch (FormatException)
        {
            return PasswordVerificationResult.Failed;
        }
    }
}
