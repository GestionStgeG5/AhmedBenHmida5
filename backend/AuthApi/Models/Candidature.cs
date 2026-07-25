namespace AuthApi.Models;

public class Candidature
{
    public int Id { get; set; }

    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;

    // Offre de stage associée à cette candidature
    public int StageOfferId { get; set; }
    public StageOffer? StageOffer { get; set; }

    // Statuts possibles : "En attente", "Acceptée", "Refusée", "Stage en cours"
    public string Statut { get; set; } = "En attente";

    public DateTime DateCandidature { get; set; } = DateTime.UtcNow;
}
