using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.Models;

public class User
{
    public int UserId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã nhân viên.")]
    [StringLength(20)]
    [Display(Name = "Mã nhân viên")]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
    [RegularExpression("^(Admin|Employee)$", ErrorMessage = "Vai trò chỉ được là Admin hoặc Employee.")]
    [StringLength(20)]
    [Display(Name = "Vai trò")]
    public string Role { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn phòng ban.")]
    [Display(Name = "Phòng ban")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
}
