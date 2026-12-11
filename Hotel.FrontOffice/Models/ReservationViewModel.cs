namespace Hotel.FrontOffice.Models
{
    public class ReservationViewModel
    {
        public Reservation Reservation { get; set; } = new();

        public string NumeroChambre { get; set; } = "";

        public string TypeChambre { get; set; } = "";

        public string ImageUrl { get; set; } = "";

        public bool PeutAnnuler { get; set; }

        public int NombreNuits =>
            (Reservation.DateDepart.Date -
             Reservation.DateArrivee.Date).Days;
    }
}