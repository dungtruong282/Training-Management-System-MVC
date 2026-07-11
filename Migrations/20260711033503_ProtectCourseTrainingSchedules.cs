using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class ProtectCourseTrainingSchedules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSchedules_Courses_CourseId",
                table: "TrainingSchedules");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSchedules_Courses_CourseId",
                table: "TrainingSchedules",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSchedules_Courses_CourseId",
                table: "TrainingSchedules");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSchedules_Courses_CourseId",
                table: "TrainingSchedules",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
