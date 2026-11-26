using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseTech.Migrations
{
    /// <inheritdoc />
    public partial class AddContactMessageReplyFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReplied",
                table: "ContactMessages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RepliedDate",
                table: "ContactMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReplyCompletedDate",
                table: "ContactMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyMessage",
                table: "ContactMessages",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReplyOperationId",
                table: "ContactMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReplyStartedDate",
                table: "ContactMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyStatus",
                table: "ContactMessages",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "NotStarted");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_CreatedDate",
                table: "ContactMessages",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsRead_CreatedDate",
                table: "ContactMessages",
                columns: new[] { "IsRead", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_IsReplied_CreatedDate",
                table: "ContactMessages",
                columns: new[] { "IsReplied", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ContactMessages_ReplyOperationId",
                table: "ContactMessages",
                column: "ReplyOperationId",
                unique: true,
                filter: "[ReplyOperationId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_CreatedDate",
                table: "ContactMessages");

            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_IsRead_CreatedDate",
                table: "ContactMessages");

            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_IsReplied_CreatedDate",
                table: "ContactMessages");

            migrationBuilder.DropIndex(
                name: "IX_ContactMessages_ReplyOperationId",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "IsReplied",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "RepliedDate",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "ReplyCompletedDate",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "ReplyMessage",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "ReplyOperationId",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "ReplyStartedDate",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "ReplyStatus",
                table: "ContactMessages");
        }
    }
}
