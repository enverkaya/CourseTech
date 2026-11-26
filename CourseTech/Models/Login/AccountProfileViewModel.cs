namespace CourseTech.Models.Login
{
    // Profil görünümüne yalnızca oturum sahibinin gösterim bilgileri aktarılır.
    public record AccountProfileViewModel(string FullName, string UserName, string Role);
}
