namespace AuthApi.Models;

public class StageOffer
{
    public int Id { get; set; }

    // Intitulé du poste (obligatoire)
    public string Titre { get; set; } = string.Empty;

    // Département / Service (obligatoire)
    public string Departement { get; set; } = string.Empty;

    // Description détaillée du stage (obligatoire)
    public string Description { get; set; } = string.Empty;

    // Technologies requises (optionnel)
    public string? TechnologiesRequises { get; set; }

    // Durée du stage en mois
    public int DureeMois { get; set; }

    // Niveau d'étude requis
    public string? NiveauEtude { get; set; }

    // Nombre de postes disponibles
    public int NombrePostes { get; set; } = 1;

    // Statut par défaut : "Publiée"
    public string Statut { get; set; } = "Publiée";

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    // Email de l'utilisateur (issu du token JWT) qui a créé l'offre
    public string? CreePar { get; set; }
}
