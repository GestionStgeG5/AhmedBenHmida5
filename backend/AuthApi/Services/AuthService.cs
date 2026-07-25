using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace AuthApi.Services;

public class AuthService
{
    private readonly IConfiguration _configuration;
    private readonly List<User> _users;

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;

        // Utilisateurs de démonstration en mémoire.
        // A remplacer par un accès à une vraie base de données en production.
        _users = new List<User>
        {
            new User
            {
                Id = 1,
                Email = "admin@example.com",
                PasswordHash = HashPassword("Admin123!"),
                Role = "Admin",
                FullName = "Administrateur"
            },
            new User
            {
                Id = 2,
                Email = "user@example.com",
                PasswordHash = HashPassword("User123!"),
                Role = "User",
                FullName = "Utilisateur Standard"
            }
        };
    }

    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public LoginResponse? Authenticate(string email, string password)
    {
        var user = _users.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

        if (user is null)
        {
            return null;
        }

        var hashedInput = HashPassword(password);
        if (!string.Equals(user.PasswordHash, hashedInput, StringComparison.Ordinal))
        {
            return null;
        }

        var (token, expiresAt) = GenerateJwtToken(user);

        return new LoginResponse
        {
            Token = token,
            Email = user.Email,
            Role = user.Role,
            FullName = user.FullName,
            ExpiresAt = expiresAt
        };
    }

    private (string token, DateTime expiresAt) GenerateJwtToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"]!;
        var jwtIssuer = _configuration["Jwt:Issuer"]!;
        var jwtAudience = _configuration["Jwt:Audience"]!;
        var expiryMinutes = int.Parse(_configuration["Jwt:ExpiryMinutes"] ?? "60");

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("fullName", user.FullName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
