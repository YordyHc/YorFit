namespace YorFit.Api.DTOs.Authentication;

public sealed record LoginResponseDTO(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    string Role);
