namespace Hotel.BackOffice.Models
{
    public class Utilisateur
    {
        public string Id { get; set; } = "";

        public string NomUtilisateur { get; set; } = "";

        public string Email { get; set; } = "";

        public string Role { get; set; } = "";

        public bool EmailConfirme { get; set; }
    }
}