using AuthApi.Data;
using AuthApi.Dtos;
using AuthApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Seuls les utilisateurs connectés peuvent gérer les offres de stage
public class StageOffersController : ControllerBase
{
    private readonly AppDbContext _context;

    public StageOffersController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retourne la liste de toutes les offres de stage, les plus récentes en premier.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var offres = await _context.StageOffers
            .OrderByDescending(o => o.DateCreation)
            .ToListAsync();

        return Ok(offres);
    }

    /// <summary>
    /// Retourne le détail d'une offre de stage par son identifiant.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var offre = await _context.StageOffers.FindAsync(id);

        if (offre is null)
        {
            return NotFound(new { message = "Offre de stage introuvable" });
        }

        return Ok(offre);
    }

    /// <summary>
    /// Crée une nouvelle offre de stage. Le statut est automatiquement "Publiée".
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStageOfferRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Certains champs obligatoires sont manquants ou invalides",
                errors = ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value!.Errors.Select(err => err.ErrorMessage).ToArray()
                    )
            });
        }

        var email = User.FindFirstValue(JwtRegisteredClaimNames.Email);

        var offre = new StageOffer
        {
            Titre = request.Titre.Trim(),
            Departement = request.Departement.Trim(),
            Description = request.Description.Trim(),
            TechnologiesRequises = request.TechnologiesRequises?.Trim(),
            DureeMois = request.DureeMois,
            NiveauEtude = request.NiveauEtude,
            NombrePostes = request.NombrePostes,
            Statut = "Publiée", // Statut par défaut imposé côté serveur
            DateCreation = DateTime.UtcNow,
            CreePar = email
        };

        _context.StageOffers.Add(offre);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = offre.Id }, offre);
    }
}
