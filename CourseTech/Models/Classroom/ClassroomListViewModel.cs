namespace CourseTech.Models.Classroom
{
    public class ClassroomListViewModel
    {
        // Listelenecek sınıfları tutar.
        public List<ClassroomViewModel> Classrooms { get; set; }
            = new List<ClassroomViewModel>();

        // Arama metnini tutar.
        public string? SearchTerm { get; set; }

        // Mevcut sayfayı tutar.
        public int Page { get; set; } = 1;

        // Sayfa başına gösterilecek kayıt sayısı.
        public int PageSize { get; set; } = 10;

        // Toplam kayıt sayısını tutar.
        public int TotalCount { get; set; }

        // Toplam sayfa sayısını hesaplar.
        // Kayıt bulunmasa bile en az 1 sayfa döndürür.
        public int TotalPages =>
            Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
    }
}