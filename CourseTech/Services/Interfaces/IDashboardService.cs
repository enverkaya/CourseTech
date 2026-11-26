using CourseTech.Models.Dashboard;

namespace CourseTech.Services.Interfaces
{
    public interface IDashboardService
    {
        // Kullanıcının yetkilerine ve seçilen eğitim dönemine
        // göre Dashboard bilgilerini getirir.
        // Dönem seçilmemişse aktif eğitim dönemi kullanılır.
        Task<DashboardViewModel> GetDashboardAsync(
            bool canViewTeachers,
            bool canViewAdminContent,
            int? academicPeriodId = null,
            CancellationToken cancellationToken = default);
    }
}