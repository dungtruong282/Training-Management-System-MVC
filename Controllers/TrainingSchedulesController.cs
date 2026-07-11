using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers;

[Authorize]
public class TrainingSchedulesController : Controller
{
    private readonly ApplicationDbContext _context;

    public TrainingSchedulesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var schedules = await _context.TrainingSchedules
            .Include(schedule => schedule.Course)
            .Include(schedule => schedule.Instructor)
            .ToListAsync();

        return View(schedules);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var schedule = await FindScheduleWithRelationsAsync(id.Value);
        if (schedule == null)
        {
            return NotFound();
        }

        return View(schedule);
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
    public async Task<IActionResult> Create([Bind("CourseId,InstructorId,StartDateTime,EndDateTime,Location,Notes")] TrainingSchedule schedule)
    {
        await ValidateScheduleAsync(schedule);

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(schedule.CourseId, schedule.InstructorId);
            return View(schedule);
        }

        _context.Add(schedule);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Thêm lịch đào tạo thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var schedule = await _context.TrainingSchedules.FindAsync(id);
        if (schedule == null)
        {
            return NotFound();
        }

        await LoadDropdownsAsync(schedule.CourseId, schedule.InstructorId);
        return View(schedule);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TrainingScheduleId,CourseId,InstructorId,StartDateTime,EndDateTime,Location,Notes")] TrainingSchedule schedule)
    {
        if (id != schedule.TrainingScheduleId)
        {
            return NotFound();
        }

        await ValidateScheduleAsync(schedule, schedule.TrainingScheduleId);

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(schedule.CourseId, schedule.InstructorId);
            return View(schedule);
        }

        _context.Update(schedule);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Cập nhật lịch đào tạo thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var schedule = await FindScheduleWithRelationsAsync(id.Value);
        if (schedule == null)
        {
            return NotFound();
        }

        return View(schedule);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var schedule = await _context.TrainingSchedules.FindAsync(id);
        if (schedule != null)
        {
            _context.TrainingSchedules.Remove(schedule);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Xóa lịch đào tạo thành công.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateScheduleAsync(TrainingSchedule schedule, int? excludedScheduleId = null)
    {
        var courseExists = schedule.CourseId > 0 &&
            await _context.Courses.AnyAsync(course => course.CourseId == schedule.CourseId);
        if (schedule.CourseId > 0 && !courseExists)
        {
            ModelState.AddModelError(nameof(TrainingSchedule.CourseId),
                "Khóa học được chọn không tồn tại.");
        }

        var instructorExists = schedule.InstructorId > 0 &&
            await _context.Instructors.AnyAsync(instructor => instructor.InstructorId == schedule.InstructorId);
        if (schedule.InstructorId > 0 && !instructorExists)
        {
            ModelState.AddModelError(nameof(TrainingSchedule.InstructorId),
                "Giảng viên được chọn không tồn tại.");
        }

        var validTimeRange = schedule.EndDateTime > schedule.StartDateTime;
        if (!validTimeRange)
        {
            ModelState.AddModelError(nameof(TrainingSchedule.EndDateTime),
                "Thời gian kết thúc phải muộn hơn thời gian bắt đầu.");
        }

        if (instructorExists && validTimeRange)
        {
            var hasOverlap = await _context.TrainingSchedules.AnyAsync(existing =>
                existing.InstructorId == schedule.InstructorId &&
                existing.StartDateTime < schedule.EndDateTime &&
                existing.EndDateTime > schedule.StartDateTime &&
                (!excludedScheduleId.HasValue || existing.TrainingScheduleId != excludedScheduleId.Value));

            if (hasOverlap)
            {
                ModelState.AddModelError(nameof(TrainingSchedule.InstructorId),
                    "Giảng viên đã có lịch đào tạo trong khoảng thời gian này.");
            }
        }
    }

    private async Task LoadDropdownsAsync(int? selectedCourseId = null, int? selectedInstructorId = null)
    {
        var courses = await _context.Courses.ToListAsync();
        var instructors = await _context.Instructors.ToListAsync();

        ViewBag.CourseId = new SelectList(
            courses.OrderBy(course => course.CourseCode).Select(course => new
            {
                course.CourseId,
                DisplayName = $"{course.CourseCode} - {course.CourseName}"
            }),
            "CourseId", "DisplayName", selectedCourseId);

        ViewBag.InstructorId = new SelectList(
            instructors.OrderBy(instructor => instructor.InstructorCode).Select(instructor => new
            {
                instructor.InstructorId,
                DisplayName = $"{instructor.InstructorCode} - {instructor.FullName}"
            }),
            "InstructorId", "DisplayName", selectedInstructorId);
    }

    private Task<TrainingSchedule?> FindScheduleWithRelationsAsync(int id)
    {
        return _context.TrainingSchedules
            .Include(schedule => schedule.Course)
            .Include(schedule => schedule.Instructor)
            .FirstOrDefaultAsync(schedule => schedule.TrainingScheduleId == id);
    }
}
