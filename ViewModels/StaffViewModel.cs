using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.ViewModels;

public class StaffViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(100), Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Role { get; set; } = "Nurse";

    public bool IsActive { get; set; } = true;

    public int? DoctorId { get; set; }

    [MinLength(6), Display(Name = "Password")]
    public string? Password { get; set; }
}
