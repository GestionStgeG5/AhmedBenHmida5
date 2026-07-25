using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos;

public class CreateCandidatureRequest
{
    [Required(ErrorMessage = "Le nom est obligatoire")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'offre de stage associée est obligatoire")]
    public int StageOfferId { get; set; }
}

public class UpdateCandidatureStatutRequest
{
    [Required]
    public string Statut { get; set; } = string.Empty;
}

public class AddCommentaireRequest
{
    [Required(ErrorMessage = "Le commentaire est obligatoire")]
    public string Commentaire { get; set; } = string.Empty;
}
