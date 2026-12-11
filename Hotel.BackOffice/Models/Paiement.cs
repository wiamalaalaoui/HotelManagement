using System;

namespace Hotel.BackOffice.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }

        public int IdReservation { get; set; }

        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; }
            = DateTime.Now;

        public string ModePaiement { get; set; } = "";

        public string Reference { get; set; } = "";

        public string Statut { get; set; } = "Validé";

        public string ReferenceReservation { get; set; } = "";

        public string NomClient { get; set; } = "";

        public decimal MontantReservation { get; set; }
    }
}