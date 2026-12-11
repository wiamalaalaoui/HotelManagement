using System.ComponentModel.DataAnnotations;

namespace Hotel.FrontOffice.Models
{
    public class Employe
    {
        [Key]
        public int IdEmploye { get; set; }

        public string UtilisateurId { get; set; } = "";

        public string Nom { get; set; } = "";

        public string Prenom { get; set; } = "";

        public string Email { get; set; } = "";

        public string Telephone { get; set; } = "";

        public string Poste { get; set; } = "";

        public DateTime DateEmbauche { get; set; } = DateTime.Today;

        public bool EstActif { get; set; } = true;
    }
}