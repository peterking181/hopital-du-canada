using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Insurance
{
    public int Id { get; set; }

    [Required, MaxLength(150), Display(Name = "Company Name")]
    public string NomCieAss { get; set; } = string.Empty;

    [MaxLength(20), Display(Name = "Phone")]
    public string? Telephone { get; set; }

    [MaxLength(150), EmailAddress, Display(Name = "Email")]
    public string? Email { get; set; }

    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
