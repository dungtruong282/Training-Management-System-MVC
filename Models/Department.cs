using System.ComponentModel.DataAnnotations;

namespace TrainingManagementSystem.Models;

public class Department
{
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã phòng ban.")]
    [StringLength(20)]
    [Display(Name = "Mã phòng ban")]
    public string DepartmentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên phòng ban.")]
    [StringLength(100)]
    [Display(Name = "Tên phòng ban")]
    public string DepartmentName { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
