using System;

namespace Hotel.BackOffice.Models
{
    public class Client
    {
        public int IdClient { get; set; }

        public string? UtilisateurId { get; set; }

        public string Nom { get; set; } = "";

        public string Prenom { get; set; } = "";

        public string Email { get; set; } = "";

        public string Telephone { get; set; } = "";

        public string Adresse { get; set; } = "";

        public string Ville { get; set; } = "";

        public string Pays { get; set; } = "Maroc";

        public DateTime DateInscription { get; set; }
            = DateTime.Now;

        public bool EstActif { get; set; } = true;

        public string NomComplet => Nom + " " + Prenom;
    }
}