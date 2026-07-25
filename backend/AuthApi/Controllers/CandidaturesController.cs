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
public class CandidaturesController : ControllerBase
{
    // Statuts autorisés pour une candidature
    private static readonly string[] StatutsValides =
    {
        "En attente", "Acceptée", "Refusée", "Stage en cours"
    };

    private readonly AppDbContext _context;

    public CandidaturesController(AppDbContext context)
    {
        _context = context;
    }

    private string CurrentUserEmail =>
        User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? "utilisateur inconnu";

    /// <summary>
    /// Liste toutes les candidatures, avec le titre de l'offre associée.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var candidatures = await _context.Candidatures
            .Include(c => c.StageOffer)
            .OrderByDescending(c => c.DateCandidature)
            .Select(c => new
            {
                c.Id,
                c.Nom,
                c.Prenom,
                c.Email,
                c.Telephone,
                c.StageOfferId,
                OffreTitre = c.StageOffer != null ? c.StageOffer.Titre : null,
                c.Statut,
                c.DateCandidature
            })
            .ToListAsync();

        return Ok(candidatures);
    }

    /// <summary>
    /// Détail d'une candidature, incluant son historique trié par date décroissante.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var candidature = await _context.Candidatures
            .Include(c => c.StageOffer)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (candidature is null)
        {
            return NotFound(new { message = "Candidature introuvable" });
        }

        var historique = await _context.HistoriqueCandidatures
            .Where(h => h.CandidatureId == id)
            .OrderByDescending(h => h.Date)
            .ToListAsync();

        return Ok(new
        {
            candidature.Id,
            candidature.Nom,
            candidature.Prenom,
            candidature.Email,
            candidature.Telephone,
            candidature.StageOfferId,
            OffreTitre = candidature.StageOffer?.Titre,
            candidature.Statut,
            candidature.DateCandidature,
            Historique = historique
        });
    }

    /// <summary>
    /// Retourne uniquement l'historique d'une candidature, trié par date décroissante.
    /// </summary>
    [HttpGet("{id:int}/historique")]
    public async Task<IActionResult> GetHistorique(int id)
    {
        var candidatureExiste = await _context.Candidatures.AnyAsync(c => c.Id == id);
        if (!candidatureExiste)
        {
            return NotFound(new { message = "Candidature introuvable" });
        }

        var historique = await _context.HistoriqueCandidatures
            .Where(h => h.CandidatureId == id)
            .OrderByDescending(h => h.Date)
            .ToListAsync();

        return Ok(historique);
    }

    /// <summary>
    /// Crée une nouvelle candidature pour une offre de stage (statut initial "En attente").
    /// Une entrée d'historique "Création" est automatiquement ajoutée.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCandidatureRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Champs invalides", errors = ModelState });
        }

        var offreExiste = await _context.StageOffers.AnyAsync(o => o.Id == request.StageOfferId);
        if (!offreExiste)
        {
            return BadRequest(new { message = "L'offre de stage sélectionnée n'existe pas" });
        }

        var candidature = new Candidature
        {
            Nom = request.Nom.Trim(),
            Prenom = request.Prenom.Trim(),
            Email = request.Email.Trim(),
            Telephone = request.Telephone.Trim(),
            StageOfferId = request.StageOfferId,
            Statut = "En attente",
            DateCandidature = DateTime.UtcNow
        };

        _context.Candidatures.Add(candidature);
        await _context.SaveChangesAsync();

        _context.HistoriqueCandidatures.Add(new HistoriqueCandidature
        {
            CandidatureId = candidature.Id,
            Date = DateTime.UtcNow,
            Action = "Création",
            Details = "Candidature déposée",
            Utilisateur = CurrentUserEmail
        });
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = candidature.Id }, candidature);
    }

    /// <summary>
    /// Met à jour le statut d'une candidature (ex : passer à "Acceptée" ou "Refusée").
    /// Chaque changement de statut est automatiquement tracé dans l'historique.
    /// Le passage à "Stage en cours" se fait automatiquement lors de la création du stagiaire.
    /// </summary>
    [HttpPut("{id:int}/statut")]
    public async Task<IActionResult> UpdateStatut(int id, [FromBody] UpdateCandidatureStatutRequest request)
    {
        if (!StatutsValides.Contains(request.Statut))
        {
            return BadRequest(new { message = "Statut invalide" });
        }

        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature is null)
        {
            return NotFound(new { message = "Candidature introuvable" });
        }

        var ancienStatut = candidature.Statut;
        candidature.Statut = request.Statut;

        _context.HistoriqueCandidatures.Add(new HistoriqueCandidature
        {
            CandidatureId = candidature.Id,
            Date = DateTime.UtcNow,
            Action = "Statut modifié",
            Details = $"{ancienStatut} -> {request.Statut}",
            Utilisateur = CurrentUserEmail
        });

        await _context.SaveChangesAsync();

        return Ok(candidature);
    }

    /// <summary>
    /// Ajoute un commentaire libre à l'historique d'une candidature.
    /// </summary>
    [HttpPost("{id:int}/commentaire")]
    public async Task<IActionResult> AddCommentaire(int id, [FromBody] AddCommentaireRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Commentaire))
        {
            return BadRequest(new { message = "Le commentaire ne peut pas être vide" });
        }

        var candidatureExiste = await _context.Candidatures.AnyAsync(c => c.Id == id);
        if (!candidatureExiste)
        {
            return NotFound(new { message = "Candidature introuvable" });
        }

        var entree = new HistoriqueCandidature
        {
            CandidatureId = id,
            Date = DateTime.UtcNow,
            Action = "Commentaire",
            Details = request.Commentaire.Trim(),
            Utilisateur = CurrentUserEmail
        };

        _context.HistoriqueCandidatures.Add(entree);
        await _context.SaveChangesAsync();

        return Ok(entree);
    }
}
