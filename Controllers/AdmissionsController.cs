using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize]
public class AdmissionsController : Controller
{
    private readonly HospitalDbContext _db;

    public AdmissionsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var admissions = await _db.Admissions
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Bed).ThenInclude(b => b!.Department)
            .OrderByDescending(a => a.DateAdmission)
            .ToListAsync();

        return View(admissions);
    }

    public async Task<IActionResult> Details(int id)
    {
        var admission = await _db.Admissions
            .Include(a => a.Patient).ThenInclude(p => p!.Insurance)
            .Include(a => a.Doctor)
            .Include(a => a.Bed).ThenInclude(b => b!.Department)
            .Include(a => a.Bed).ThenInclude(b => b!.BedType)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (admission == null) return NotFound();
        return View(admission);
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    public async Task<IActionResult> Create()
    {
        await PopulateLists();
        return View(new Admission { DateAdmission = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Doctor,Nurse")]
    public async Task<IActionResult> Create(Admission admission, bool createNewBed = false,
        string? newBedNumber = null, int? newBedDepartmentId = null, int? newBedTypeId = null)
    {
        if (createNewBed && !string.IsNullOrWhiteSpace(newBedNumber))
        {
            var newBed = new Bed
            {
                NumLit = newBedNumber.Trim(),
                DepartmentId = newBedDepartmentId,
                BedTypeId = newBedTypeId,
                Occupe = false
            };
            _db.Beds.Add(newBed);
            await _db.SaveChangesAsync();
            admission.BedId = newBed.Id;
            ModelState.Remove(nameof(Admission.BedId));
        }

        if (!ModelState.IsValid)
        {
            await PopulateLists(admission.PatientId, admission.DoctorId, admission.BedId);
            return View(admission);
        }

        if (admission.BedId.HasValue)
        {
            var bed = await _db.Beds.FindAsync(admission.BedId);
            if (bed != null) bed.Occupe = true;
        }

        _db.Admissions.Add(admission);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Admission recorded successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Doctor,Nurse")]
    public async Task<IActionResult> Edit(int id)
    {
        var admission = await _db.Admissions.FindAsync(id);
        if (admission == null) return NotFound();

        await PopulateLists(admission.PatientId, admission.DoctorId, admission.BedId);
        return View(admission);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Doctor,Nurse")]
    public async Task<IActionResult> Edit(int id, Admission admission)
    {
        if (id != admission.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateLists(admission.PatientId, admission.DoctorId, admission.BedId);
            return View(admission);
        }

        var old = await _db.Admissions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (old?.BedId != admission.BedId)
        {
            if (old?.BedId.HasValue == true)
            {
                var oldBed = await _db.Beds.FindAsync(old.BedId);
                if (oldBed != null) oldBed.Occupe = false;
            }
            if (admission.BedId.HasValue)
            {
                var newBed = await _db.Beds.FindAsync(admission.BedId);
                if (newBed != null) newBed.Occupe = true;
            }
        }

        _db.Admissions.Update(admission);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Admission updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Discharge(int id)
    {
        var admission = await _db.Admissions
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (admission == null) return NotFound();
        return View(admission);
    }

    [HttpPost, ActionName("Discharge"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DischargeConfirmed(int id)
    {
        var admission = await _db.Admissions.Include(a => a.Bed).FirstOrDefaultAsync(a => a.Id == id);
        if (admission == null) return NotFound();

        admission.DateConge = DateTime.Today;
        if (admission.Bed != null) admission.Bed.Occupe = false;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Patient discharged successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLists(int? patientId = null, int? doctorId = null, int? bedId = null)
    {
        var patients = await _db.Patients.OrderBy(p => p.Nom).ToListAsync();
        var doctors = await _db.Doctors.OrderBy(d => d.Nom).ToListAsync();
        var beds = await _db.Beds
            .Include(b => b.Department)
            .Include(b => b.BedType)
            .Where(b => !b.Occupe || b.Id == bedId)
            .OrderBy(b => b.NumLit)
            .ToListAsync();

        ViewBag.PatientList = new SelectList(patients, "Id", "FullName", patientId);
        ViewBag.DoctorList = new SelectList(doctors, "Id", "FullName", doctorId);
        ViewBag.BedList = new SelectList(
            beds.Select(b => new
            {
                b.Id,
                Display = $"{b.NumLit} - {b.Department?.NomDep ?? "N/A"} ({b.BedType?.NomType ?? "Standard"})"
            }),
            "Id", "Display", bedId);
        ViewBag.DepartmentList = new SelectList(
            await _db.Departments.OrderBy(d => d.NomDep).ToListAsync(), "Id", "NomDep");
        ViewBag.BedTypeList = new SelectList(
            await _db.BedTypes.OrderBy(t => t.NomType).ToListAsync(), "Id", "NomType");
    }
}
