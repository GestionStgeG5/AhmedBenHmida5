using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Route protégée : nécessite un token JWT valide
public class DashboardController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email);
        var fullName = User.FindFirstValue("fullName");

        return Ok(new
        {
            message = $"Bienvenue {fullName}",
            role,
            email,
            data = role == "Admin"
                ? "Données réservées à l'administrateur (gestion des utilisateurs, statistiques globales...)"
                : "Données de l'espace utilisateur standard"
        });
    }
}
