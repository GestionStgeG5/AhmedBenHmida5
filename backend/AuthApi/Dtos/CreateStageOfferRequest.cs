using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos;

public class CreateStageOfferRequest
{
    [Required(ErrorMessage = "L'intitulé du poste est obligatoire")]
    [MaxLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le département/service est obligatoire")]
    [MaxLength(150)]
    public string Departement { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description détaillée du stage est obligatoire")]
    [MinLength(10, ErrorMessage = "La description doit contenir au moins 10 caractères")]
    public string Description { get; set; } = string.Empty;

    public string? TechnologiesRequises { get; set; }

    [Range(1, 24, ErrorMessage = "La durée doit être comprise entre 1 et 24 mois")]
    public int DureeMois { get; set; } = 1;

    public string? NiveauEtude { get; set; }

    [Range(1, 100, ErrorMessage = "Le nombre de postes doit être supérieur à 0")]
    public int NombrePostes { get; set; } = 1;
}
