using System;

namespace Hotel.BackOffice.Models
{
    public class Reservation
    {
        public int IdReservation { get; set; }

        public string Reference { get; set; } = "";

        public string ClientId { get; set; } = "";

        public int IdChambre { get; set; }

        public DateTime DateReservation { get; set; }

        public DateTime DateArrivee { get; set; }

        public DateTime DateDepart { get; set; }

        public int NombrePersonnes { get; set; }

        public decimal MontantTotal { get; set; }

        public string Statut { get; set; } = "En attente";

        public string QrCode { get; set; } = "";

        public string NomClient { get; set; } = "";

        public string EmailClient { get; set; } = "";

        public string NumeroChambre { get; set; } = "";

        public string TypeChambre { get; set; } = "";

        public int NombreNuits =>
            (DateDepart.Date - DateArrivee.Date).Days;
    }
}