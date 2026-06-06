using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Leave
{
    public int Id { get; set; }

    [Required, Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime DateDebut { get; set; }

    [Required, Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime DateFin { get; set; }

    [MaxLength(300), Display(Name = "Reason")]
    public string? Raison { get; set; }

    [MaxLength(20), Display(Name = "Status")]
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

    [Required, Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public int DurationDays => (int)(DateFin - DateDebut).TotalDays + 1;
}
