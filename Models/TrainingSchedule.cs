using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.Models;

public class TrainingSchedule
{
    public int TrainingScheduleId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn khóa học.")]
    [Display(Name = "Khóa học")]
    public int CourseId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn giảng viên.")]
    [Display(Name = "Giảng viên")]
    public int InstructorId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập thời gian bắt đầu.")]
    [Display(Name = "Thời gian bắt đầu")]
    public DateTime StartDateTime { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập thời gian kết thúc.")]
    [Display(Name = "Thời gian kết thúc")]
    public DateTime EndDateTime { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa điểm.")]
    [StringLength(200)]
    [Display(Name = "Địa điểm")]
    public string Location { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    public Course? Course { get; set; }
    public Instructor? Instructor { get; set; }
}
