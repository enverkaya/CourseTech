namespace CourseTech.Entities
{
    public class FrequentlyAskedQuestion
    {
        // Sıkça sorulan sorunun benzersiz kimlik numarası
        public int Id { get; set; }

        // Sıkça sorulan sorunun metni
        public string Question { get; set; } = string.Empty;

        // Sorunun cevap metni
        public string Answer { get; set; } = string.Empty;

        // Sorunun ekranda gösterilme sırası
        public int DisplayOrder { get; set; }
    }
}