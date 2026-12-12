
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public static class TestAuthHelper
{
    private const string Key =
        "TestKey12345678901234567890123456789012";

    public static string CreateAdminToken() =>
        CreateToken("Admin", "1");

    public static string CreateCustomerToken() =>
        CreateToken("Customer", "1");

    public static string CreateCustomerTokenForUser(string userId) =>
        CreateToken("Customer", userId);

    public static string CreateToken(
        string role,
        DateTime? expires = null)
    {
        return CreateToken(
            role,
            "1",
            expires);
    }

    private static string CreateToken(
        string role,
        string userId,
        DateTime? expires = null)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, $"Test {role}"),
            new Claim(ClaimTypes.Email, $"{role.ToLower()}@test.com"),
            new Claim(ClaimTypes.Role, role)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "ECommerce.Api",
            audience: "ECommerce.UI",
            claims: claims,
            expires: expires ?? DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static string CreateExpiredToken() =>
        CreateToken("Customer", DateTime.UtcNow.AddMinutes(-30));
}
