using HospitalNLH.Data;
using HospitalNLH.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalNLH.Controllers;

[Authorize(Roles = "Admin")]
public class DepartmentsController : Controller
{
    private readonly HospitalDbContext _db;

    public DepartmentsController(HospitalDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var depts = await _db.Departments
            .Include(d => d.Beds)
            .OrderBy(d => d.NomDep)
            .ToListAsync();
        return View(depts);
    }

    public IActionResult Create() => View(new Department());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department dept)
    {
        if (!ModelState.IsValid) return View(dept);

        _db.Departments.Add(dept);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Department created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept == null) return NotFound();
        return View(dept);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department dept)
    {
        if (id != dept.Id) return BadRequest();
        if (!ModelState.IsValid) return View(dept);

        _db.Departments.Update(dept);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Department updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var dept = await _db.Departments.FindAsync(id);
        if (dept == null) return NotFound();

        _db.Departments.Remove(dept);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Department deleted.";
        return RedirectToAction(nameof(Index));
    }
}
