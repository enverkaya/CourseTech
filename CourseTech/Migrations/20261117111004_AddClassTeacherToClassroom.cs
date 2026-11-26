using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseTech.Migrations
{
    /// <inheritdoc />
    public partial class AddClassTeacherToClassroom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClassTeacherId",
                table: "Classrooms",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_ClassTeacherId",
                table: "Classrooms",
                column: "ClassTeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms",
                column: "ClassTeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_ClassTeacherId",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "ClassTeacherId",
                table: "Classrooms");
        }
    }
}
