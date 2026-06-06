using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize(Roles = "Admin")]
public class InsuranceController : Controller
{
    private readonly HospitalDbContext _db;

    public InsuranceController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var insurances = await _db.Insurances
            .Include(i => i.Patients)
            .OrderBy(i => i.NomCieAss)
            .ToListAsync();
        return View(insurances);
    }

    public IActionResult Create() => View(new Insurance());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Insurance insurance)
    {
        if (!ModelState.IsValid) return View(insurance);

        _db.Insurances.Add(insurance);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Insurance provider added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var insurance = await _db.Insurances.FindAsync(id);
        if (insurance == null) return NotFound();
        return View(insurance);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Insurance insurance)
    {
        if (id != insurance.Id) return BadRequest();
        if (!ModelState.IsValid) return View(insurance);

        _db.Insurances.Update(insurance);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Insurance provider updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var insurance = await _db.Insurances.FindAsync(id);
        if (insurance == null) return NotFound();

        _db.Insurances.Remove(insurance);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Insurance provider removed.";
        return RedirectToAction(nameof(Index));
    }
}
