using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.Models;

public class Instructor
{
    public int InstructorId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã giảng viên.")]
    [StringLength(20)]
    [Display(Name = "Mã giảng viên")]
    public string InstructorCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(20)]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng ban.")]
    [Display(Name = "Phòng ban")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
    public ICollection<TrainingSchedule> TrainingSchedules { get; set; } = new List<TrainingSchedule>();
}
