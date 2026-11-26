namespace CourseTech.Models.Student
{
    public class StudentListViewModel
    {
        // Listelenecek öğrenciler.
        public List<StudentViewModel> Students { get; set; } = new();

        // Arama kutusundaki değer.
        public string? SearchTerm { get; set; }

        // Mevcut sayfa numarası.
        public int Page { get; set; } = 1;

        // Sayfa başına gösterilecek kayıt sayısı.
        public int PageSize { get; set; } = 10;

        // Toplam öğrenci sayısı.
        public int TotalCount { get; set; }

        // Toplam sayfa sayısı.
        public int TotalPages =>
            Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
    }
}