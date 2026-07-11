using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Data;
using TrainingManagementSystem.DTOs.Courses;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Controllers.Api;

[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CoursesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseApiResponseDto>>> GetCourses()
    {
        var courses = await _context.Courses
            .Include(course => course.Department)
            .ToListAsync();

        return Ok(courses.Select(MapToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseApiResponseDto>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(item => item.Department)
            .FirstOrDefaultAsync(item => item.CourseId == id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(course));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseApiResponseDto>> CreateCourse(CreateCourseApiDto dto)
    {
        var courseCode = dto.CourseCode.Trim();
        await ValidateCourseAsync(courseCode, dto.DepartmentId);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var course = new Course
        {
            CourseCode = courseCode,
            CourseName = dto.CourseName.Trim(),
            Description = dto.Description,
            DurationHours = dto.DurationHours,
            DepartmentId = dto.DepartmentId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        await _context.Entry(course).Reference(item => item.Department).LoadAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, MapToResponse(course));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCourse(int id, UpdateCourseApiDto dto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        var courseCode = dto.CourseCode.Trim();
        await ValidateCourseAsync(courseCode, dto.DepartmentId, id);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        course.CourseCode = courseCode;
        course.CourseName = dto.CourseName.Trim();
        course.Description = dto.Description;
        course.DurationHours = dto.DurationHours;
        course.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        if (await _context.TrainingSchedules.AnyAsync(schedule => schedule.CourseId == id))
        {
            return Conflict(new
            {
                message = "Không thể xóa khóa học vì đang được sử dụng trong lịch đào tạo."
            });
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task ValidateCourseAsync(string courseCode, int departmentId, int? excludedCourseId = null)
    {
        var normalizedCode = courseCode.ToUpper();
        if (await _context.Courses.AnyAsync(course =>
                course.CourseCode.ToUpper() == normalizedCode &&
                (!excludedCourseId.HasValue || course.CourseId != excludedCourseId.Value)))
        {
            ModelState.AddModelError(nameof(CreateCourseApiDto.CourseCode),
                "Mã khóa học đã tồn tại. Vui lòng nhập mã khác.");
        }

        if (departmentId > 0 &&
            !await _context.Departments.AnyAsync(department => department.DepartmentId == departmentId))
        {
            ModelState.AddModelError(nameof(CreateCourseApiDto.DepartmentId),
                "Phòng ban được chọn không tồn tại.");
        }
    }

    private static CourseApiResponseDto MapToResponse(Course course)
    {
        return new CourseApiResponseDto
        {
            CourseId = course.CourseId,
            CourseCode = course.CourseCode,
            CourseName = course.CourseName,
            Description = course.Description,
            DurationHours = course.DurationHours,
            DepartmentId = course.DepartmentId,
            DepartmentCode = course.Department?.DepartmentCode ?? string.Empty,
            DepartmentName = course.Department?.DepartmentName ?? string.Empty
        };
    }
}
