using System.ComponentModel.DataAnnotations;

namespace HospitalNLH.Models;

public class BedType
{
    public int Id { get; set; }

    [Required, MaxLength(100), Display(Name = "Bed Type")]
    public string NomType { get; set; } = string.Empty;

    public ICollection<Bed> Beds { get; set; } = new List<Bed>();
}
