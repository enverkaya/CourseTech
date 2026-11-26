using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseTech.Models.Student
{
    public class StudentViewModel
    {
        // Öğrencinin kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin adı.
        [Required(ErrorMessage = "Öğrenci adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Öğrenci adı en fazla 100 karakter olabilir.")]
        public string FirstName { get; set; } = string.Empty;

        // Öğrencinin soyadı.
        [Required(ErrorMessage = "Öğrenci soyadı zorunludur.")]
        [StringLength(100, ErrorMessage = "Öğrenci soyadı en fazla 100 karakter olabilir.")]
        public string LastName { get; set; } = string.Empty;

        // Öğrencinin telefon numarası.
        [StringLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
        public string? PhoneNumber { get; set; }

        // Öğrencinin doğum tarihi.
        public DateTime? BirthDate { get; set; }

        // Öğrencinin kayıtlı olduğu sınıfın adı.
        public string ClassroomName { get; set; } = string.Empty;

        // Velinin adı ve soyadı.
        [Required(ErrorMessage = "Veli adı soyadı zorunludur.")]
        [StringLength(150, ErrorMessage = "Veli adı soyadı en fazla 150 karakter olabilir.")]
        public string ParentFullName { get; set; } = string.Empty;

        // Velinin telefon numarası.
        [Required(ErrorMessage = "Veli telefon numarası zorunludur.")]
        [StringLength(20, ErrorMessage = "Veli telefon numarası en fazla 20 karakter olabilir.")]
        public string ParentPhoneNumber { get; set; } = string.Empty;

        // Velinin öğrenciye yakınlık derecesi.
        [Required(ErrorMessage = "Veli yakınlık derecesi zorunludur.")]
        [StringLength(50, ErrorMessage = "Veli yakınlık derecesi en fazla 50 karakter olabilir.")]
        public string ParentRelationship { get; set; } = string.Empty;

        // Öğrencinin eğitim türü.
        [Required(ErrorMessage = "Eğitim türü zorunludur.")]
        [StringLength(20, ErrorMessage = "Eğitim türü en fazla 20 karakter olabilir.")]
        public string EducationType { get; set; } = string.Empty;

        // Öğrencinin sınıf kimliği.
        // Öğrencinin sınıfı bulunmuyorsa null olabilir.
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir sınıf seçiniz.")]
        public int? ClassroomId { get; set; }

        // Sınıf seçim listesi.
        public IEnumerable<SelectListItem> ClassroomOptions { get; set; } = new List<SelectListItem>();
    }
}