using System.ComponentModel.DataAnnotations;

namespace Hotel.FrontOffice.Models
{
    public class Alerte
    {
        [Key]
        public int IdAlerte { get; set; }

        public string Titre { get; set; } = "";

        public string Message { get; set; } = "";

        public string Type { get; set; } = "";

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public bool EstLue { get; set; } = false;

        public int? IdReservation { get; set; }
    }
}