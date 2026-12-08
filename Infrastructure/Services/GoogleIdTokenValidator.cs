using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services;

public sealed class GoogleIdTokenValidator : IGoogleIdTokenValidator
{
    private const string MetadataAddress = "https://accounts.google.com/.well-known/openid-configuration";
    private readonly string? _clientId;
    private readonly ConfigurationManager<OpenIdConnectConfiguration> _configurationManager;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();

    public GoogleIdTokenValidator(IConfiguration configuration)
    {
        _clientId = configuration["Google:ClientId"];
        _configurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            MetadataAddress,
            new OpenIdConnectConfigurationRetriever(),
            new HttpDocumentRetriever { RequireHttps = true });
    }

    public async Task<GoogleUserInfo?> ValidateAsync(string idToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_clientId))
            throw new InvalidOperationException("Google client ID is not configured. Set Google:ClientId.");

        try
        {
            var metadata = await _configurationManager.GetConfigurationAsync(cancellationToken);
            var principal = _tokenHandler.ValidateToken(idToken, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuers = ["https://accounts.google.com", "accounts.google.com"],
                ValidateAudience = true,
                ValidAudience = _clientId,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = metadata.SigningKeys,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.FromMinutes(2)
            }, out _);

            var subject = GetClaim(principal, "sub", ClaimTypes.NameIdentifier);
            var email = GetClaim(principal, "email", ClaimTypes.Email);
            var emailVerified = GetClaim(principal, "email_verified");
            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(email)
                || !bool.TryParse(emailVerified, out var verified) || !verified)
                return null;

            var firstName = GetClaim(principal, "given_name", ClaimTypes.GivenName) ?? "Google";
            var lastName = GetClaim(principal, "family_name", ClaimTypes.Surname) ?? "User";
            return new GoogleUserInfo(subject, email, firstName, lastName);
        }
        catch (SecurityTokenException)
        {
            return null;
        }
    }

    private static string? GetClaim(ClaimsPrincipal principal, params string[] claimTypes) =>
        principal.Claims.FirstOrDefault(claim => claimTypes.Contains(claim.Type, StringComparer.Ordinal))?.Value;
}
