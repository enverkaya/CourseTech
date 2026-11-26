
namespace CourseTech.Models.Teacher
{
    public class TeacherListViewModel
    {
        // Öğretmen kayıtlarının listesi
        public List<TeacherViewModel> Teachers { get; set; } = new();

        // Öğretmen adı veya branşına göre arama metni
        public string? SearchTerm { get; set; }

        // Bulunulan sayfa numarası
        public int Page { get; set; } = 1;

        // Bir sayfada gösterilecek öğretmen sayısı
        public int PageSize { get; set; } = 10;

        // Arama sonucunda bulunan toplam öğretmen sayısı
        public int TotalCount { get; set; }

        // Toplam sayfa sayısını hesaplar
        public int TotalPages => PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
    }
}
