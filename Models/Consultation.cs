using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Consultation
{
    public int Id { get; set; }

    [Required, Display(Name = "Date & Time")]
    public DateTime DateConsultation { get; set; } = DateTime.Now;

    [MaxLength(200), Display(Name = "Reason")]
    public string? Motif { get; set; }

    [MaxLength(1000), Display(Name = "Notes")]
    public string? Notes { get; set; }

    [MaxLength(20), Display(Name = "Status")]
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled

    [Required, Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required, Display(Name = "Doctor")]
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
}
