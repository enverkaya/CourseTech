
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseTech.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSiteSettingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kullanılmayacak LinkedIn bağlantısı sütununu kaldırır.
            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "SiteSettings");

            // Kullanılmayacak Twitter bağlantısı sütununu kaldırır.
            migrationBuilder.DropColumn(
                name: "TwitterUrl",
                table: "SiteSettings");

            // Header ve Footer için kurum adı sütununu ekler.
            migrationBuilder.AddColumn<string>(
                name: "SiteName",
                table: "SiteSettings",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            // Instagram bağlantısı için yeni sütun oluşturur.
            migrationBuilder.AddColumn<string>(
                name: "InstagramUrl",
                table: "SiteSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Yeni eklenen kurum adı sütununu kaldırır.
            migrationBuilder.DropColumn(
                name: "SiteName",
                table: "SiteSettings");

            // Instagram bağlantısı sütununu kaldırır.
            migrationBuilder.DropColumn(
                name: "InstagramUrl",
                table: "SiteSettings");

            // Eski Twitter bağlantısı sütununu geri oluşturur.
            migrationBuilder.AddColumn<string>(
                name: "TwitterUrl",
                table: "SiteSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            // Eski LinkedIn bağlantısı sütununu geri oluşturur.
            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "SiteSettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
