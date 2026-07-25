namespace AuthApi.Models;

public class Stagiaire
{
    public int Id { get; set; }

    // Lien vers la candidature d'origine (dont il reprend les infos)
    public int CandidatureId { get; set; }
    public Candidature? Candidature { get; set; }

    // Lien automatique vers l'offre de stage associée
    public int StageOfferId { get; set; }
    public StageOffer? StageOffer { get; set; }

    // Informations reprises automatiquement de la candidature
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;

    // Champs supplémentaires obligatoires saisis à la création du dossier stagiaire
    public string Departement { get; set; } = string.Empty;
    public string Encadrant { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
