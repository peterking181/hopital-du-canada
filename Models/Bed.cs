using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Bed
{
    public int Id { get; set; }

    [Required, MaxLength(20), Display(Name = "Bed Number")]
    public string NumLit { get; set; } = string.Empty;

    [Display(Name = "Occupied")]
    public bool Occupe { get; set; } = false;

    [Display(Name = "Bed Type")]
    public int? BedTypeId { get; set; }
    public BedType? BedType { get; set; }

    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public ICollection<Admission> Admissions { get; set; } = new List<Admission>();
}
