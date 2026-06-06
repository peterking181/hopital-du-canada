using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HospitalNLH.Controllers;

[Authorize]
public class LeavesController : Controller
{
    private readonly HospitalDbContext _db;

    public LeavesController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var query = _db.Leaves.Include(l => l.Doctor).AsQueryable();

        if (User.IsInRole("Doctor"))
        {
            var doctorIdClaim = User.FindFirstValue("DoctorId");
            if (int.TryParse(doctorIdClaim, out int doctorId))
                query = query.Where(l => l.DoctorId == doctorId);
        }

        return View(await query.OrderByDescending(l => l.DateDebut).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDoctorList();
        return View(new Leave { DateDebut = DateTime.Today, DateFin = DateTime.Today.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Leave leave)
    {
        if (leave.DateFin < leave.DateDebut)
            ModelState.AddModelError("DateFin", "End date must be after start date.");

        if (!ModelState.IsValid)
        {
            await PopulateDoctorList(leave.DoctorId);
            return View(leave);
        }

        _db.Leaves.Add(leave);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Leave request submitted.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var leave = await _db.Leaves.FindAsync(id);
        if (leave == null) return NotFound();

        leave.Status = status;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Leave request {status.ToLower()}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var leave = await _db.Leaves.FindAsync(id);
        if (leave == null) return NotFound();

        _db.Leaves.Remove(leave);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Leave deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDoctorList(int? selectedId = null)
    {
        ViewBag.DoctorList = new SelectList(
            await _db.Doctors.OrderBy(d => d.Nom).ToListAsync(), "Id", "FullName", selectedId);
    }
}
