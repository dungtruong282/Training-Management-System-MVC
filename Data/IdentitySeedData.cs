using Microsoft.AspNetCore.Identity;
using TrainingManagementSystem.Models;

namespace TrainingManagementSystem.Data;

public static class IdentitySeedData
{
    private static readonly string[] Roles = ["Admin", "Employee"];
    private const string AdminEmail = "admin@tms.local";
    private const string AdminPassword = "Admin123!";
    private const string EmployeeEmail = "employee@tms.local";
    private const string EmployeePassword = "Employee123!";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                EnsureSucceeded(roleResult, $"Không thể tạo vai trò {roleName}");
            }
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(admin, AdminPassword);
            EnsureSucceeded(createResult, "Không thể tạo tài khoản Admin mặc định");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(roleResult, "Không thể gán vai trò Admin");
        }

        var employee = await userManager.FindByEmailAsync(EmployeeEmail);
        if (employee == null)
        {
            employee = new ApplicationUser
            {
                UserName = EmployeeEmail,
                Email = EmployeeEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(employee, EmployeePassword);
            EnsureSucceeded(createResult, "Không thể tạo tài khoản Employee mặc định");
        }

        if (!await userManager.IsInRoleAsync(employee, "Employee"))
        {
            var roleResult = await userManager.AddToRoleAsync(employee, "Employee");
            EnsureSucceeded(roleResult, "Không thể gán vai trò Employee");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message}: {errors}");
        }
    }
}
