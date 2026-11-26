using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseTech.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentOperationId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OperationId",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OperationId",
                table: "Payments",
                column: "OperationId",
                unique: true,
                filter: "[OperationId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_OperationId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "OperationId",
                table: "Payments");
        }
    }
}
