namespace CourseTech.Models.Student
{
    public class StudentDetailsViewModel
    {
        // Öğrencinin kimlik numarası.
        public int Id { get; set; }

        // Öğrencinin adı.
        public string FirstName { get; set; } = string.Empty;

        // Öğrencinin soyadı.
        public string LastName { get; set; } = string.Empty;

        // Öğrencinin telefon numarası.
        public string? PhoneNumber { get; set; }

        // Öğrencinin doğum tarihi.
        public DateTime? BirthDate { get; set; }

        // Velinin adı ve soyadı.
        public string ParentFullName { get; set; } = string.Empty;

        // Velinin telefon numarası.
        public string ParentPhoneNumber { get; set; } = string.Empty;

        // Velinin öğrenciye yakınlık derecesi.
        public string ParentRelationship { get; set; } = string.Empty;

        // Öğrencinin eğitim türü.
        public string EducationType { get; set; } = string.Empty;

        // Öğrencinin kayıt tarihi.
        public DateTime RegistrationDate { get; set; }

        // Öğrencinin kayıtlı olduğu sınıfın kimlik numarası.
        // Sınıf silindiğinde null olabilir.
        public int? ClassroomId { get; set; }

        // Öğrencinin kayıtlı olduğu sınıfın adı.
        public string ClassroomName { get; set; } = string.Empty;
    }
}