using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments { get; set; }
    public new DbSet<User> Users { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<TrainingSchedule> TrainingSchedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TrainingSchedule>()
            .HasOne(schedule => schedule.Instructor)
            .WithMany(instructor => instructor.TrainingSchedules)
            .HasForeignKey(schedule => schedule.InstructorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<TrainingSchedule>()
            .HasOne(schedule => schedule.Course)
            .WithMany(course => course.TrainingSchedules)
            .HasForeignKey(schedule => schedule.CourseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
