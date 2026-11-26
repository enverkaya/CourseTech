using CourseTech.Entities;
using Microsoft.AspNetCore.Identity;

namespace CourseTech.Data
{
    public static class IdentitySeeder
    {
        // Sistemin başlangıç rollerini ve ilk Admin hesabını oluşturur
        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            // Identity kullanıcı ve rol yöneticilerini alır
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Rol ve ilk Admin oluşturma adımlarının yarım kalmış bir hesap
            // bırakmaması için bütün seed işlemini atomik yürütür.
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            // Sistemde kullanılacak roller
            string[] roles = { "Admin", "Manager", "Staff" };

            // Eksik olan rolleri oluşturur
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"'{role}' rolü oluşturulamadı: " +
                            string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Sistemde Admin rolüne sahip kullanıcıları kontrol eder
            var adminUsers = await userManager.GetUsersInRoleAsync("Admin");

            // Birden fazla Admin varsa uygulamanın başlamasını engeller
            if (adminUsers.Count > 1)
            {
                throw new InvalidOperationException(
                    "Sistemde birden fazla Admin hesabı bulundu.");
            }

            // Admin zaten varsa tekrar oluşturmaz
            if (adminUsers.Count == 1)
            {
                await transaction.CommitAsync();
                return;
            }

            // İlk Admin kullanıcı adını yapılandırmadan alır
            var adminUserName = configuration["SeedAdmin:UserName"];

            // İlk Admin şifresini yapılandırmadan alır
            var adminPassword = configuration["SeedAdmin:Password"];

            // Kullanıcı adı veya şifre eksikse işlemi durdurur
            if (string.IsNullOrWhiteSpace(adminUserName) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "İlk Admin hesabı için kullanıcı adı ve şifre tanımlanmalıdır.");
            }

            // Aynı kullanıcı adına sahip hesap olup olmadığını kontrol eder
            var existingUser = await userManager.FindByNameAsync(adminUserName);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Admin için belirlenen kullanıcı adı zaten kullanılıyor.");
            }

            // İlk Admin hesabını hazırlar
            var admin = new ApplicationUser
            {
                FirstName = "Sistem",
                LastName = "Yöneticisi",
                UserName = adminUserName,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            // Admin hesabını Identity üzerinden oluşturur
            var createResult = await userManager.CreateAsync(
                admin, adminPassword);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin hesabı oluşturulamadı: " +
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }

            // Oluşturulan kullanıcıya Admin rolünü verir
            var roleResultAdmin = await userManager.AddToRoleAsync(
                admin, "Admin");

            if (!roleResultAdmin.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin rolü atanamadı: " +
                    string.Join(", ", roleResultAdmin.Errors.Select(e => e.Description)));
            }

            await transaction.CommitAsync();
        }
    }
}
