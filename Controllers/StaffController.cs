using HospitalNLH.Data;
using HospitalNLH.Models;
using HospitalNLH.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HospitalNLH.Controllers;

[Authorize(Roles = "Admin")]
public class StaffController : Controller
{
    private readonly HospitalDbContext _db;

    public StaffController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var staff = await _db.Users
            .Include(u => u.Doctor)
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .ToListAsync();
        return View(staff);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDoctorList();
        return View(new StaffViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StaffViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 6)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 6 characters.");

        if (await _db.Users.AnyAsync(u => u.Username == model.Username))
            ModelState.AddModelError(nameof(model.Username), "Username is already taken.");

        if (!ModelState.IsValid)
        {
            await PopulateDoctorList(model.DoctorId);
            return View(model);
        }

        var user = new AppUser
        {
            FullName = model.FullName,
            Username = model.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password!),
            Role = model.Role,
            IsActive = model.IsActive,
            DoctorId = model.Role == "Doctor" ? model.DoctorId : null,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"{user.FullName} added to staff.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        await PopulateDoctorList(user.DoctorId);
        return View(new StaffViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.Username,
            Role = user.Role,
            IsActive = user.IsActive,
            DoctorId = user.DoctorId
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StaffViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!string.IsNullOrWhiteSpace(model.Password) && model.Password.Length < 6)
            ModelState.AddModelError(nameof(model.Password), "Password must be at least 6 characters.");

        if (await _db.Users.AnyAsync(u => u.Username == model.Username && u.Id != id))
            ModelState.AddModelError(nameof(model.Username), "Username is already taken.");

        if (!ModelState.IsValid)
        {
            await PopulateDoctorList(model.DoctorId);
            return View(model);
        }

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.FullName = model.FullName;
        user.Username = model.Username;
        user.Role = model.Role;
        user.IsActive = model.IsActive;
        user.DoctorId = model.Role == "Doctor" ? model.DoctorId : null;

        if (!string.IsNullOrWhiteSpace(model.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

        await _db.SaveChangesAsync();
        TempData["Success"] = $"{user.FullName} updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (id == currentUserId)
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"{user.FullName} removed from staff.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDoctorList(int? selectedId = null)
    {
        ViewBag.DoctorList = new SelectList(
            await _db.Doctors.OrderBy(d => d.Nom).ToListAsync(), "Id", "FullName", selectedId);
    }
}
