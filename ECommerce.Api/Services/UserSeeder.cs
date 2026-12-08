
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class UserSeeder
{
    private readonly ECommerceDbContext _context;
    private readonly IPasswordHasher<User> _hasher;
    private readonly IConfiguration _configuration;

    public UserSeeder(
        ECommerceDbContext context,
        IPasswordHasher<User> hasher,
        IConfiguration configuration)
    {
        _context = context;
        _hasher = hasher;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        var accounts = new[]
        {
            new
            {
                Name = "Admin",
                Email = _configuration["SeedUsers:AdminEmail"],
                Password = _configuration["SeedUsers:AdminPassword"],
                Role = "Admin"
            },
            new
            {
                Name = "Sample Customer",
                Email = _configuration["SeedUsers:CustomerEmail"],
                Password = _configuration["SeedUsers:CustomerPassword"],
                Role = "Customer"
            }
        };

        foreach (var account in accounts)
        {
            if (string.IsNullOrWhiteSpace(account.Email) ||
                string.IsNullOrWhiteSpace(account.Password))
            {
                throw new InvalidOperationException(
                    "Sample account configuration is missing.");
            }

            var email = account.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.Email == email))
                continue;

            var user = new User
            {
                Name = account.Name,
                Email = email,
                Role = account.Role,
                IsActive = true
            };

            user.PasswordHash = _hasher.HashPassword(
                user, account.Password);

            _context.Users.Add(user);
        }

        await _context.SaveChangesAsync();
    }
}
