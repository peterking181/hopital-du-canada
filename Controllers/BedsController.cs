using HospitalNLH.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize(Roles = "Admin")]
public class BedsController : Controller
{
    private readonly HospitalDbContext _db;

    public BedsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var beds = await _db.Beds
            .Include(b => b.Department)
            .Include(b => b.BedType)
            .OrderBy(b => b.Department!.NomDep)
            .ThenBy(b => b.NumLit)
            .ToListAsync();
        return View(beds);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var bed = await _db.Beds.FindAsync(id);
        if (bed == null) return NotFound();

        _db.Beds.Remove(bed);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Bed removed.";
        return RedirectToAction(nameof(Index));
    }
}
