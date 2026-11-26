using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseTech.Models.Classroom
{
    public class ClassroomViewModel
    {
        // Sınıfın benzersiz kimlik numarası.
        public int Id { get; set; }

        // Sınıfın adı.
        [Required(ErrorMessage = "Sınıf adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Sınıf adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Sınıf Adı")]
        public string Name { get; set; } = string.Empty;

        // Sınıfın öğrenci kapasitesi.
        [Required(ErrorMessage = "Öğrenci kapasitesi zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Kapasite en az 1 olmalıdır.")]
        [Display(Name = "Öğrenci Kapasitesi")]
        public int Capacity { get; set; }

        // Sınıf hakkında açıklama.
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        // Sınıfın aktiflik durumu.
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        // Sınıf öğretmeninin ID değeri.
        // Öğretmen silindiğinde boş kalabilir.
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir sınıf öğretmeni seçiniz.")]
        [Display(Name = "Sınıf Öğretmeni")]
        public int? ClassTeacherId { get; set; }

        // Sınıfa atanacak ders öğretmenlerinin ID değerleri.
        [Display(Name = "Ders Öğretmenleri")]
        public List<int> SelectedTeacherIds { get; set; } = new();

        // Öğretmen seçim listesi.
        public List<SelectListItem> TeacherOptions { get; set; } = new();
    }
}