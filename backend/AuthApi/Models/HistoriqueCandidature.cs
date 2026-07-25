namespace AuthApi.Models;

public class HistoriqueCandidature
{
    public int Id { get; set; }

    public int CandidatureId { get; set; }
    public Candidature? Candidature { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    // Ex : "Création", "Statut modifié", "Commentaire"
    public string Action { get; set; } = string.Empty;

    // Détail complémentaire, ex : "En attente -> Acceptée"
    public string? Details { get; set; }

    // Email de l'utilisateur (issu du token JWT) ayant effectué l'action
    public string Utilisateur { get; set; } = string.Empty;
}
