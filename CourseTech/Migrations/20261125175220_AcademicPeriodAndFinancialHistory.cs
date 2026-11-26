using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseTech.Migrations
{
    /// <inheritdoc />
    public partial class AcademicPeriodAndFinancialHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentPaymentPlans_Students_StudentId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Students",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AcademicPeriodId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "StudentId",
                table: "StudentPaymentPlans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AcademicPeriodId",
                table: "StudentPaymentPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OriginalStudentId",
                table: "StudentPaymentPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ParentFullName",
                table: "StudentPaymentPlans",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ParentPhoneNumber",
                table: "StudentPaymentPlans",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentClassroomName",
                table: "StudentPaymentPlans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StudentDeletedDate",
                table: "StudentPaymentPlans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentEducationType",
                table: "StudentPaymentPlans",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentFirstName",
                table: "StudentPaymentPlans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentLastName",
                table: "StudentPaymentPlans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentPhoneNumber",
                table: "StudentPaymentPlans",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AcademicPeriodId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InstallmentNumber",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentClassroomName",
                table: "Payments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentEducationType",
                table: "Payments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentFirstName",
                table: "Payments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentLastName",
                table: "Payments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AcademicPeriodId",
                table: "Installments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcademicPeriodId",
                table: "Classrooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AcademicPeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicPeriods", x => x.Id);
                    table.CheckConstraint("CK_AcademicPeriod_DateRange", "[EndDate] >= [StartDate]");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_AcademicPeriodId",
                table: "Students",
                column: "AcademicPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPaymentPlans_AcademicPeriodId",
                table: "StudentPaymentPlans",
                column: "AcademicPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPaymentPlans_OriginalStudentId",
                table: "StudentPaymentPlans",
                column: "OriginalStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_AcademicPeriodId",
                table: "Payments",
                column: "AcademicPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Installments_AcademicPeriodId",
                table: "Installments",
                column: "AcademicPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_AcademicPeriodId",
                table: "Classrooms",
                column: "AcademicPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicPeriods_IsActive",
                table: "AcademicPeriods",
                column: "IsActive",
                unique: true,
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicPeriods_Name",
                table: "AcademicPeriods",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_AcademicPeriods_AcademicPeriodId",
                table: "Classrooms",
                column: "AcademicPeriodId",
                principalTable: "AcademicPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms",
                column: "ClassTeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_AcademicPeriods_AcademicPeriodId",
                table: "Installments",
                column: "AcademicPeriodId",
                principalTable: "AcademicPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_AcademicPeriods_AcademicPeriodId",
                table: "Payments",
                column: "AcademicPeriodId",
                principalTable: "AcademicPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentPaymentPlans_AcademicPeriods_AcademicPeriodId",
                table: "StudentPaymentPlans",
                column: "AcademicPeriodId",
                principalTable: "AcademicPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentPaymentPlans_Students_StudentId",
                table: "StudentPaymentPlans",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_AcademicPeriods_AcademicPeriodId",
                table: "Students",
                column: "AcademicPeriodId",
                principalTable: "AcademicPeriods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_AcademicPeriods_AcademicPeriodId",
                table: "Classrooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_AcademicPeriods_AcademicPeriodId",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_AcademicPeriods_AcademicPeriodId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentPaymentPlans_AcademicPeriods_AcademicPeriodId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentPaymentPlans_Students_StudentId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_AcademicPeriods_AcademicPeriodId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "AcademicPeriods");

            migrationBuilder.DropIndex(
                name: "IX_Students_AcademicPeriodId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_StudentPaymentPlans_AcademicPeriodId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropIndex(
                name: "IX_StudentPaymentPlans_OriginalStudentId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropIndex(
                name: "IX_Payments_AcademicPeriodId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Installments_AcademicPeriodId",
                table: "Installments");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_AcademicPeriodId",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "AcademicPeriodId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AcademicPeriodId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "OriginalStudentId",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "ParentFullName",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "ParentPhoneNumber",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentClassroomName",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentDeletedDate",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentEducationType",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentFirstName",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentLastName",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "StudentPhoneNumber",
                table: "StudentPaymentPlans");

            migrationBuilder.DropColumn(
                name: "AcademicPeriodId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InstallmentNumber",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StudentClassroomName",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StudentEducationType",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StudentFirstName",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "StudentLastName",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "AcademicPeriodId",
                table: "Installments");

            migrationBuilder.DropColumn(
                name: "AcademicPeriodId",
                table: "Classrooms");

            migrationBuilder.AlterColumn<int>(
                name: "ClassroomId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "StudentId",
                table: "StudentPaymentPlans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Teachers_ClassTeacherId",
                table: "Classrooms",
                column: "ClassTeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentPaymentPlans_Students_StudentId",
                table: "StudentPaymentPlans",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classrooms_ClassroomId",
                table: "Students",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
