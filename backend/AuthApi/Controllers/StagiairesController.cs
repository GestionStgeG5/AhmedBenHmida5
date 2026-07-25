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
[Authorize]
public class StagiairesController : ControllerBase
{
    private readonly AppDbContext _context;

    public StagiairesController(AppDbContext context)
    {
        _context = context;
    }

    private string CurrentUserEmail =>
        User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? "utilisateur inconnu";

    /// <summary>
    /// Liste tous les dossiers stagiaires créés, avec l'offre de stage associée.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var stagiaires = await _context.Stagiaires
            .Include(s => s.StageOffer)
            .OrderByDescending(s => s.DateCreation)
            .Select(s => new
            {
                s.Id,
                s.CandidatureId,
                s.StageOfferId,
                OffreTitre = s.StageOffer != null ? s.StageOffer.Titre : null,
                s.Nom,
                s.Prenom,
                s.Email,
                s.Telephone,
                s.Departement,
                s.Encadrant,
                s.DateDebut,
                s.DateFin,
                s.DateCreation
            })
            .ToListAsync();

        return Ok(stagiaires);
    }

    /// <summary>
    /// Crée un dossier stagiaire à partir d'une candidature ACCEPTÉE.
    /// - Reprend automatiquement Nom/Prénom/Email/Téléphone de la candidature
    /// - Exige Département, Encadrant, Date de début, Date de fin
    /// - Lie automatiquement le stagiaire à l'offre de stage associée à la candidature
    /// - Fait passer le statut de la candidature à "Stage en cours"
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStagiaireRequest request)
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

        if (request.DateFin <= request.DateDebut)
        {
            return BadRequest(new { message = "La date de fin doit être postérieure à la date de début" });
        }

        var candidature = await _context.Candidatures
            .FirstOrDefaultAsync(c => c.Id == request.CandidatureId);

        if (candidature is null)
        {
            return NotFound(new { message = "Candidature introuvable" });
        }

        // Seule une candidature Acceptée peut donner lieu à la création d'un stagiaire
        if (candidature.Statut != "Acceptée")
        {
            return BadRequest(new
            {
                message = "Seule une candidature avec le statut \"Acceptée\" peut donner lieu à la création d'un stagiaire"
            });
        }

        // Empêche de créer deux fois un stagiaire pour la même candidature
        var dejaExistant = await _context.Stagiaires
            .AnyAsync(s => s.CandidatureId == candidature.Id);
        if (dejaExistant)
        {
            return BadRequest(new { message = "Un dossier stagiaire existe déjà pour cette candidature" });
        }

        var stagiaire = new Stagiaire
        {
            CandidatureId = candidature.Id,
            // Lien automatique vers l'offre associée à la candidature
            StageOfferId = candidature.StageOfferId,
            // Informations reprises automatiquement de la candidature
            Nom = candidature.Nom,
            Prenom = candidature.Prenom,
            Email = candidature.Email,
            Telephone = candidature.Telephone,
            // Champs supplémentaires obligatoires saisis par l'utilisateur
            Departement = request.Departement.Trim(),
            Encadrant = request.Encadrant.Trim(),
            DateDebut = request.DateDebut,
            DateFin = request.DateFin,
            DateCreation = DateTime.UtcNow
        };

        _context.Stagiaires.Add(stagiaire);

        // Le statut de la candidature passe à "Stage en cours"
        var ancienStatut = candidature.Statut;
        candidature.Statut = "Stage en cours";

        // Trace automatiquement ce changement de statut dans l'historique
        _context.HistoriqueCandidatures.Add(new HistoriqueCandidature
        {
            CandidatureId = candidature.Id,
            Date = DateTime.UtcNow,
            Action = "Statut modifié",
            Details = $"{ancienStatut} -> Stage en cours (dossier stagiaire créé)",
            Utilisateur = CurrentUserEmail
        });

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = stagiaire.Id }, stagiaire);
    }
}
