using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.DTOs.Courses;

public class CreateCourseApiDto
{
    [Required(ErrorMessage = "Vui lòng nhập mã khóa học.")]
    [StringLength(20, ErrorMessage = "Mã khóa học không được vượt quá 20 ký tự.")]
    public string CourseCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên khóa học.")]
    [StringLength(150, ErrorMessage = "Tên khóa học không được vượt quá 150 ký tự.")]
    public string CourseName { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
    public string? Description { get; set; }

    [Range(1, 10000, ErrorMessage = "Thời lượng phải lớn hơn 0.")]
    public int DurationHours { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng ban.")]
    public int DepartmentId { get; set; }
}
