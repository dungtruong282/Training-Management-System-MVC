using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers;

[Authorize]
public class UsersController : Controller
{
    private static readonly string[] AllowedRoles = ["Admin", "Employee"];
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .Include(user => user.Department)
            .ToListAsync();

        return View(users);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.UserId == id);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeCode,FullName,Email,PhoneNumber,Role,DepartmentId")] User user)
    {
        user.Email = user.Email.Trim();
        await ValidateUserAsync(user);

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(user.DepartmentId, user.Role);
            return View(user);
        }

        _context.Add(user);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm người dùng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        await LoadDropdownsAsync(user.DepartmentId, user.Role);
        return View(user);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("UserId,EmployeeCode,FullName,Email,PhoneNumber,Role,DepartmentId")] User user)
    {
        if (id != user.UserId)
        {
            return NotFound();
        }

        user.Email = user.Email.Trim();
        await ValidateUserAsync(user, user.UserId);

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(user.DepartmentId, user.Role);
            return View(user);
        }

        _context.Update(user);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cập nhật người dùng thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var user = await _context.Users
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.UserId == id);

        if (user == null)
        {
            return NotFound();
        }

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa người dùng thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = "Không thể xóa người dùng vì đang được sử dụng bởi dữ liệu khác.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateUserAsync(User user, int? excludedUserId = null)
    {
        var normalizedEmail = user.Email.ToUpper();
        var emailExists = await _context.Users.AnyAsync(item =>
            item.Email.ToUpper() == normalizedEmail &&
            (!excludedUserId.HasValue || item.UserId != excludedUserId.Value));

        if (emailExists)
        {
            ModelState.AddModelError(nameof(TrainingManagementSystem.Models.User.Email),
                "Email đã tồn tại. Vui lòng nhập email khác.");
        }

        if (!AllowedRoles.Contains(user.Role))
        {
            ModelState.AddModelError(nameof(TrainingManagementSystem.Models.User.Role),
                "Vai trò chỉ được là Admin hoặc Employee.");
        }

        if (user.DepartmentId > 0 &&
            !await _context.Departments.AnyAsync(department => department.DepartmentId == user.DepartmentId))
        {
            ModelState.AddModelError(nameof(TrainingManagementSystem.Models.User.DepartmentId),
                "Phòng ban được chọn không tồn tại.");
        }
    }

    private async Task LoadDropdownsAsync(int? selectedDepartmentId = null, string? selectedRole = null)
    {
        var departments = await _context.Departments.ToListAsync();
        ViewBag.DepartmentId = new SelectList(
            departments.OrderBy(department => department.DepartmentName),
            nameof(Department.DepartmentId),
            nameof(Department.DepartmentName),
            selectedDepartmentId);
        ViewBag.Roles = new SelectList(AllowedRoles, selectedRole);
    }
}
