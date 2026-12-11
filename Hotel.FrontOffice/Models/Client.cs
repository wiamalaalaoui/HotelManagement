using System;
using System.ComponentModel.DataAnnotations;

namespace Hotel.FrontOffice.Models
{
    public class Client
    {
        [Key]
        public int IdClient { get; set; }

        public string? UtilisateurId { get; set; }

        [Required]
        public string Nom { get; set; } = "";

        [Required]
        public string Prenom { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Phone]
        public string Telephone { get; set; } = "";

        public string Adresse { get; set; } = "";

        public string Ville { get; set; } = "";

        public string Pays { get; set; } = "Maroc";

        public DateTime DateInscription { get; set; }
            = DateTime.Now;

        public bool EstActif { get; set; } = true;
    }
}