using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Tokens.DTOs;
using Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class TokenGenerationService(IConfiguration config, ITokenRepository tokenRepository) : ITokenService
{
    private async Task<TokenDto> GenerateTokenAsync(Guid id, RoleTypes role)
    {
        var TokenKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:AccessTokenSecret"]
              ?? throw new InvalidOperationException("Jwt:AccessTokenSecret ayarı bulunamadı.")));
        var Descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim("role", role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
               }),
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            Expires = DateTime.UtcNow.AddMinutes(double.Parse(config["Jwt:AccessTokenExpirationInMinutes"]
                ?? throw new InvalidOperationException("Jwt:AccessTokenExpirationInMinutes ayarı bulunamadı."))),
            SigningCredentials = new SigningCredentials(TokenKey, SecurityAlgorithms.HmacSha256)
        };

        var CreatedToken = new JsonWebTokenHandler().CreateToken(Descriptor);
        return new TokenDto(id, CreatedToken, Descriptor.Expires.Value);
    }

    public async Task<(TokenDto, TokenDto)> GenerateTokensAsync(
    Guid userId, RoleTypes role, string? existingRefreshToken, CancellationToken cancellationToken = default)
    {
        var days = int.Parse(config["RefreshTokenExpirationInDays"]
            ?? throw new InvalidOperationException("RefreshTokenExpirationInDays ayarı bulunamadı."));

        if (!string.IsNullOrWhiteSpace(existingRefreshToken))
        {
            await tokenRepository.RevokeAsync(userId, existingRefreshToken, cancellationToken);
        }

        var accessToken = await GenerateTokenAsync(userId, role);
        var refreshToken = new TokenDto(
            userId,
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            DateTime.UtcNow.AddDays(days));

        await tokenRepository.AddAsync(refreshToken, cancellationToken);
        return (accessToken, refreshToken);
    }
}