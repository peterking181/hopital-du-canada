using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required, MaxLength(100), Display(Name = "Last Name")]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100), Display(Name = "First Name")]
    public string Prenom { get; set; } = string.Empty;

    [MaxLength(100), Display(Name = "Specialty")]
    public string? Specialite { get; set; }

    [MaxLength(20), Display(Name = "Phone")]
    public string? Telephone { get; set; }

    [MaxLength(150), EmailAddress, Display(Name = "Email")]
    public string? Email { get; set; }

    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    public AppUser? User { get; set; }

    public string FullName => $"Dr. {Prenom} {Nom}";
}
