using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize]
public class PatientsController : Controller
{
    private readonly HospitalDbContext _db;

    public PatientsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Patients.Include(p => p.Insurance).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(p =>
                p.Nom.ToLower().Contains(search) ||
                p.Prenom.ToLower().Contains(search) ||
                (p.NSS != null && p.NSS.Contains(search)) ||
                (p.Telephone != null && p.Telephone.Contains(search)));
        }

        ViewBag.Search = search;
        var patients = await query.OrderBy(p => p.Nom).ToListAsync();
        return View(patients);
    }

    public async Task<IActionResult> Details(int id)
    {
        var patient = await _db.Patients
            .Include(p => p.Insurance)
            .Include(p => p.Admissions).ThenInclude(a => a.Doctor)
            .Include(p => p.Admissions).ThenInclude(a => a.Bed).ThenInclude(b => b!.Department)
            .Include(p => p.Consultations).ThenInclude(c => c.Doctor)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null) return NotFound();
        return View(patient);
    }

    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Create()
    {
        await PopulateInsuranceList();
        return View(new Patient());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)
        {
            await PopulateInsuranceList(patient.InsuranceId);
            return View(patient);
        }

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Patient {patient.FullName} created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient == null) return NotFound();

        await PopulateInsuranceList(patient.InsuranceId);
        return View(patient);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Edit(int id, Patient patient)
    {
        if (id != patient.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateInsuranceList(patient.InsuranceId);
            return View(patient);
        }

        _db.Patients.Update(patient);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _db.Patients.Include(p => p.Insurance).FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient == null) return NotFound();

        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateInsuranceList(int? selectedId = null)
    {
        var insurances = await _db.Insurances.OrderBy(i => i.NomCieAss).ToListAsync();
        ViewBag.InsuranceList = new SelectList(insurances, "Id", "NomCieAss", selectedId);
    }
}
