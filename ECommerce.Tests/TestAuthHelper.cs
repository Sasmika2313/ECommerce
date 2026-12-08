
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public static class TestAuthHelper
{
    private const string Key = "TestKey12345678901234567890123456789012";

    public static string CreateAdminToken() => CreateToken("Admin");

    public static string CreateCustomerToken() => CreateToken("Customer");

    public static string CreateToken(string role, DateTime? expires = null)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "1"),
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
