using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã khóa học.")]
    [StringLength(20)]
    [Display(Name = "Mã khóa học")]
    public string CourseCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên khóa học.")]
    [StringLength(150)]
    [Display(Name = "Tên khóa học")]
    public string CourseName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Range(1, 10000, ErrorMessage = "Thời lượng phải lớn hơn 0.")]
    [Display(Name = "Thời lượng (giờ)")]
    public int DurationHours { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng ban.")]
    [Display(Name = "Phòng ban")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
    public ICollection<TrainingSchedule> TrainingSchedules { get; set; } = new List<TrainingSchedule>();
}
