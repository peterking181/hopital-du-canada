using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HospitalNLH.Controllers;

[Authorize]
public class ConsultationsController : Controller
{
    private readonly HospitalDbContext _db;

    public ConsultationsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? date)
    {
        var query = _db.Consultations
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .AsQueryable();

        if (User.IsInRole("Doctor"))
        {
            var doctorIdClaim = User.FindFirstValue("DoctorId");
            if (int.TryParse(doctorIdClaim, out int doctorId))
                query = query.Where(c => c.DoctorId == doctorId);
        }

        if (!string.IsNullOrWhiteSpace(date) && DateTime.TryParse(date, out var filterDate))
        {
            query = query.Where(c => c.DateConsultation.Date == filterDate.Date);
            ViewBag.FilterDate = filterDate.ToString("yyyy-MM-dd");
        }

        return View(await query.OrderByDescending(c => c.DateConsultation).ToListAsync());
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    public async Task<IActionResult> Create()
    {
        await PopulateLists();
        return View(new Consultation { DateConsultation = DateTime.Now });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Consultation consultation)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLists(consultation.PatientId, consultation.DoctorId);
            return View(consultation);
        }

        _db.Consultations.Add(consultation);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Consultation scheduled successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var consultation = await _db.Consultations.FindAsync(id);
        if (consultation == null) return NotFound();

        consultation.Status = status;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Consultation marked as {status}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var consultation = await _db.Consultations
            .Include(c => c.Patient).Include(c => c.Doctor)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (consultation == null) return NotFound();

        _db.Consultations.Remove(consultation);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Consultation deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLists(int? patientId = null, int? doctorId = null)
    {
        ViewBag.PatientList = new SelectList(
            await _db.Patients.OrderBy(p => p.Nom).ToListAsync(), "Id", "FullName", patientId);
        ViewBag.DoctorList = new SelectList(
            await _db.Doctors.OrderBy(d => d.Nom).ToListAsync(), "Id", "FullName", doctorId);
    }
}
