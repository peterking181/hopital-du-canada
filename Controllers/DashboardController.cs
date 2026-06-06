using HospitalNLH.Data;
using HospitalNLH.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly HospitalDbContext _db;

    public DashboardController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var vm = new DashboardViewModel
        {
            TotalPatients = await _db.Patients.CountAsync(),
            TotalDoctors = await _db.Doctors.CountAsync(),
            ActiveAdmissions = await _db.Admissions
                .CountAsync(a => a.DateConge == null || a.DateConge >= today),
            TodayConsultations = await _db.Consultations
                .CountAsync(c => c.DateConsultation.Date == today),
            AvailableBeds = await _db.Beds.CountAsync(b => !b.Occupe),
            TotalBeds = await _db.Beds.CountAsync(),
            PendingLeaves = await _db.Leaves.CountAsync(l => l.Status == "Pending"),

            RecentAdmissions = await _db.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Bed).ThenInclude(b => b!.Department)
                .OrderByDescending(a => a.DateAdmission)
                .Take(8)
                .Select(a => new RecentAdmissionItem
                {
                    PatientName = a.Patient != null ? a.Patient.Prenom + " " + a.Patient.Nom : "N/A",
                    DoctorName = a.Doctor != null ? "Dr. " + a.Doctor.Prenom + " " + a.Doctor.Nom : "N/A",
                    Department = a.Bed != null && a.Bed.Department != null ? a.Bed.Department.NomDep : "N/A",
                    AdmissionDate = a.DateAdmission ?? DateTime.MinValue,
                    IsActive = a.DateConge == null || a.DateConge >= today
                })
                .ToListAsync(),

            TodaySchedule = await _db.Consultations
                .Include(c => c.Patient)
                .Include(c => c.Doctor)
                .Where(c => c.DateConsultation.Date == today)
                .OrderBy(c => c.DateConsultation)
                .Take(8)
                .Select(c => new TodayConsultationItem
                {
                    PatientName = c.Patient != null ? c.Patient.Prenom + " " + c.Patient.Nom : "N/A",
                    DoctorName = c.Doctor != null ? "Dr. " + c.Doctor.Prenom + " " + c.Doctor.Nom : "N/A",
                    Time = c.DateConsultation,
                    Reason = c.Motif ?? "",
                    Status = c.Status
                })
                .ToListAsync()
        };

        return View(vm);
    }
}
