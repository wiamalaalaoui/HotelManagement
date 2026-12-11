namespace Hotel.BackOffice.Models
{
    public class Dashboard
    {
        public int NombreChambres { get; set; }

        public int ChambresDisponibles { get; set; }

        public int ChambresOccupees { get; set; }

        public int ChambresMaintenance { get; set; }

        public int NombreReservations { get; set; }

        public int ReservationsEnAttente { get; set; }

        public int ReservationsConfirmees { get; set; }

        public int ReservationsAnnulees { get; set; }

        public int NombreClients { get; set; }

        public int NombreEmployes { get; set; }

        public decimal RevenusTotal { get; set; }

        public decimal RevenusMois { get; set; }

        public double TauxOccupation { get; set; }

        public int ArriveesAujourdhui { get; set; }

        public int DepartsAujourdhui { get; set; }

        public int AlertesNonLues { get; set; }
    }
}