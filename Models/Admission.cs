using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Admission
{
    public int Id { get; set; }

    [MaxLength(200), Display(Name = "Scheduled Surgery")]
    public string? ChirurgieProgramme { get; set; }

    [Display(Name = "Admission Date")]
    [DataType(DataType.Date)]
    public DateTime? DateAdmission { get; set; } = DateTime.Today;

    [Display(Name = "Surgery Date")]
    [DataType(DataType.Date)]
    public DateTime? DateChirurgie { get; set; }

    [Display(Name = "Discharge Date")]
    [DataType(DataType.Date)]
    public DateTime? DateConge { get; set; }

    [Display(Name = "TV")]
    public bool Televiseur { get; set; } = false;

    [Display(Name = "Phone")]
    public bool Telephone { get; set; } = false;

    [Required, Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Display(Name = "Bed")]
    public int? BedId { get; set; }
    public Bed? Bed { get; set; }

    [Display(Name = "Doctor")]
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public bool IsActive => DateConge == null || DateConge >= DateTime.Today;
}
