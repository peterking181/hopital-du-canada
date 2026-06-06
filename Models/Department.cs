using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(150), Display(Name = "Department Name")]
    public string NomDep { get; set; } = string.Empty;

    [MaxLength(300), Display(Name = "Description")]
    public string? Description { get; set; }

    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}
