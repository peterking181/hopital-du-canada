using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Patient
{
    public int Id { get; set; }

    [Required, MaxLength(100), Display(Name = "Last Name")]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100), Display(Name = "First Name")]
    public string Prenom { get; set; } = string.Empty;

    [MaxLength(200), Display(Name = "Address")]
    public string? Adresse { get; set; }

    [MaxLength(100), Display(Name = "City")]
    public string? Ville { get; set; }

    [MaxLength(100), Display(Name = "Province")]
    public string? Province { get; set; }

    [MaxLength(20), Display(Name = "SSN")]
    public string? NSS { get; set; }

    [MaxLength(20), Display(Name = "Phone")]
    public string? Telephone { get; set; }

    [Display(Name = "Date of Birth")]
    [DataType(DataType.Date)]
    public DateTime? DateNaissance { get; set; }

    [Display(Name = "Insurance")]
    public int? InsuranceId { get; set; }
    public Insurance? Insurance { get; set; }

    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    public string FullName => $"{Prenom} {Nom}";
}
