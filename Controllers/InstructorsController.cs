using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers;

[Authorize]
public class InstructorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public InstructorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var instructors = await _context.Instructors
            .Include(instructor => instructor.Department)
            .ToListAsync();

        return View(instructors);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.InstructorId == id);

        if (instructor == null)
        {
            return NotFound();
        }

        return View(instructor);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadDepartmentsAsync();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("InstructorCode,FullName,Email,PhoneNumber,DepartmentId")] Instructor instructor)
    {
        NormalizeValues(instructor);
        await ValidateInstructorAsync(instructor);

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(instructor.DepartmentId);
            return View(instructor);
        }

        _context.Add(instructor);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm giảng viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null)
        {
            return NotFound();
        }

        await LoadDepartmentsAsync(instructor.DepartmentId);
        return View(instructor);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("InstructorId,InstructorCode,FullName,Email,PhoneNumber,DepartmentId")] Instructor instructor)
    {
        if (id != instructor.InstructorId)
        {
            return NotFound();
        }

        NormalizeValues(instructor);
        await ValidateInstructorAsync(instructor, instructor.InstructorId);

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(instructor.DepartmentId);
            return View(instructor);
        }

        _context.Update(instructor);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cập nhật giảng viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var instructor = await _context.Instructors
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.InstructorId == id);

        if (instructor == null)
        {
            return NotFound();
        }

        return View(instructor);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instructor = await _context.Instructors.FindAsync(id);
        if (instructor == null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa giảng viên thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Không thể xóa giảng viên vì đang được sử dụng trong lịch đào tạo.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateInstructorAsync(Instructor instructor, int? excludedInstructorId = null)
    {
        var normalizedCode = instructor.InstructorCode.ToUpper();
        var codeExists = await _context.Instructors.AnyAsync(item =>
            item.InstructorCode.ToUpper() == normalizedCode &&
            (!excludedInstructorId.HasValue || item.InstructorId != excludedInstructorId.Value));

        if (codeExists)
        {
            ModelState.AddModelError(nameof(Instructor.InstructorCode),
                "Mã giảng viên đã tồn tại. Vui lòng nhập mã khác.");
        }

        if (!string.IsNullOrWhiteSpace(instructor.Email))
        {
            var normalizedEmail = instructor.Email.ToUpper();
            var emailExists = await _context.Instructors.AnyAsync(item =>
                item.Email != null && item.Email.ToUpper() == normalizedEmail &&
                (!excludedInstructorId.HasValue || item.InstructorId != excludedInstructorId.Value));

            if (emailExists)
            {
                ModelState.AddModelError(nameof(Instructor.Email),
                    "Email đã tồn tại. Vui lòng nhập email khác.");
            }
        }

        if (instructor.DepartmentId > 0 &&
            !await _context.Departments.AnyAsync(department => department.DepartmentId == instructor.DepartmentId))
        {
            ModelState.AddModelError(nameof(Instructor.DepartmentId),
                "Phòng ban được chọn không tồn tại.");
        }
    }

    private async Task LoadDepartmentsAsync(int? selectedDepartmentId = null)
    {
        var departments = await _context.Departments.ToListAsync();
        ViewBag.DepartmentId = new SelectList(
            departments.OrderBy(department => department.DepartmentName),
            nameof(Department.DepartmentId),
            nameof(Department.DepartmentName),
            selectedDepartmentId);
    }

    private static void NormalizeValues(Instructor instructor)
    {
        instructor.InstructorCode = instructor.InstructorCode.Trim();
        instructor.Email = string.IsNullOrWhiteSpace(instructor.Email)
            ? null
            : instructor.Email.Trim();
    }
}
