using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers;

[Authorize]
public class DepartmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DepartmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Departments.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        return View(department);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DepartmentCode,DepartmentName,Description")] Department department)
    {
        department.DepartmentCode = department.DepartmentCode.Trim();

        if (await DepartmentCodeExistsAsync(department.DepartmentCode))
        {
            ModelState.AddModelError(nameof(Department.DepartmentCode),
                "Mã phòng ban đã tồn tại. Vui lòng nhập mã khác.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _context.Add(department);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm phòng ban thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        return View(department);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("DepartmentId,DepartmentCode,DepartmentName,Description")] Department department)
    {
        if (id != department.DepartmentId)
        {
            return NotFound();
        }

        department.DepartmentCode = department.DepartmentCode.Trim();

        if (await DepartmentCodeExistsAsync(department.DepartmentCode, department.DepartmentId))
        {
            ModelState.AddModelError(nameof(Department.DepartmentCode),
                "Mã phòng ban đã tồn tại. Vui lòng nhập mã khác.");
        }

        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _context.Update(department);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cập nhật phòng ban thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        return View(department);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department != null)
        {
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa phòng ban thành công.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> DepartmentCodeExistsAsync(string departmentCode, int? excludedDepartmentId = null)
    {
        var normalizedCode = departmentCode.ToUpper();

        return await _context.Departments.AnyAsync(department =>
            department.DepartmentCode.ToUpper() == normalizedCode &&
            (!excludedDepartmentId.HasValue || department.DepartmentId != excludedDepartmentId.Value));
    }
}
