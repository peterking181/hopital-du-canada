using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize(Roles = "Admin")]
public class DoctorsController : Controller
{
    private readonly HospitalDbContext _db;

    public DoctorsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Doctors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(d =>
                d.Nom.ToLower().Contains(search) ||
                d.Prenom.ToLower().Contains(search) ||
                (d.Specialite != null && d.Specialite.ToLower().Contains(search)));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(d => d.Nom).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Admissions).ThenInclude(a => a.Patient)
            .Include(d => d.Consultations).ThenInclude(c => c.Patient)
            .Include(d => d.Leaves)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null) return NotFound();
        return View(doctor);
    }

    public IActionResult Create() => View(new Doctor());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor doctor)
    {
        if (!ModelState.IsValid) return View(doctor);

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"{doctor.FullName} added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doctor doctor)
    {
        if (id != doctor.Id) return BadRequest();
        if (!ModelState.IsValid) return View(doctor);

        _db.Doctors.Update(doctor);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Doctor updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor == null) return NotFound();

        _db.Doctors.Remove(doctor);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Doctor removed successfully.";
        return RedirectToAction(nameof(Index));
    }
}
