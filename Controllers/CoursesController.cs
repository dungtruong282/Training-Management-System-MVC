using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CoursesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .Include(course => course.Department)
            .ToListAsync();

        return View(courses);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.CourseId == id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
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
    public async Task<IActionResult> Create([Bind("CourseCode,CourseName,Description,DurationHours,DepartmentId")] Course course)
    {
        course.CourseCode = course.CourseCode.Trim();
        await ValidateCourseAsync(course);

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(course.DepartmentId);
            return View(course);
        }

        _context.Add(course);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm khóa học thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        await LoadDepartmentsAsync(course.DepartmentId);
        return View(course);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CourseId,CourseCode,CourseName,Description,DurationHours,DepartmentId")] Course course)
    {
        if (id != course.CourseId)
        {
            return NotFound();
        }

        course.CourseCode = course.CourseCode.Trim();
        await ValidateCourseAsync(course, course.CourseId);

        if (!ModelState.IsValid)
        {
            await LoadDepartmentsAsync(course.DepartmentId);
            return View(course);
        }

        _context.Update(course);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cập nhật khóa học thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.CourseId == id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa khóa học thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Không thể xóa khóa học vì đang được sử dụng trong lịch đào tạo.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateCourseAsync(Course course, int? excludedCourseId = null)
    {
        var normalizedCode = course.CourseCode.ToUpper();
        var codeExists = await _context.Courses.AnyAsync(item =>
            item.CourseCode.ToUpper() == normalizedCode &&
            (!excludedCourseId.HasValue || item.CourseId != excludedCourseId.Value));

        if (codeExists)
        {
            ModelState.AddModelError(nameof(Course.CourseCode),
                "Mã khóa học đã tồn tại. Vui lòng nhập mã khác.");
        }

        if (course.DepartmentId > 0 &&
            !await _context.Departments.AnyAsync(department => department.DepartmentId == course.DepartmentId))
        {
            ModelState.AddModelError(nameof(Course.DepartmentId),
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
}
