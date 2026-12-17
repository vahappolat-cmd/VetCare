using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using VetCareSystem.Models.Entities;

namespace VetCareSystem.Security;

/// <summary>
/// MCP (/mcp) uç noktası için Bearer Token / X-Api-Key tabanlı kimlik doğrulama işleyicisi.
/// Token -> E-posta eşleşmesi appsettings.json (McpAuth:Tokens) üzerinden okunur.
/// </summary>
public class McpApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "McpApiKey";

    private readonly IConfiguration _configuration;
    private readonly UserManager<AppUser> _userManager;

    public McpApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration configuration,
        UserManager<AppUser> userManager)
        : base(options, logger, encoder)
    {
        _configuration = configuration;
        _userManager = userManager;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var token = ExtractToken();
        if (string.IsNullOrWhiteSpace(token))
        {
            return AuthenticateResult.Fail("MCP erişimi için Authorization: Bearer <token> veya X-Api-Key başlığı gereklidir.");
        }

        var tokenSection = _configuration.GetSection("McpAuth:Tokens");
        var email = tokenSection[token];
        if (string.IsNullOrWhiteSpace(email))
        {
            return AuthenticateResult.Fail("Geçersiz MCP API anahtarı.");
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return AuthenticateResult.Fail("Token ile eşleşen kullanıcı bulunamadı.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.Email ?? user.UserName ?? email),
            new(ClaimTypes.Email, user.Email ?? email)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return AuthenticateResult.Success(ticket);
    }

    private string? ExtractToken()
    {
        if (Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            var value = authHeader.ToString();
            if (value.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return value["Bearer ".Length..].Trim();
            }
        }

        if (Request.Headers.TryGetValue("X-Api-Key", out var apiKeyHeader))
        {
            return apiKeyHeader.ToString().Trim();
        }

        return null;
    }
}
