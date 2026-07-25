using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos;

public class CreateStagiaireRequest
{
    [Required(ErrorMessage = "La candidature associée est obligatoire")]
    public int CandidatureId { get; set; }

    [Required(ErrorMessage = "Le département est obligatoire")]
    public string Departement { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'encadrant est obligatoire")]
    public string Encadrant { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de début est obligatoire")]
    public DateTime DateDebut { get; set; }

    [Required(ErrorMessage = "La date de fin est obligatoire")]
    public DateTime DateFin { get; set; }
}
