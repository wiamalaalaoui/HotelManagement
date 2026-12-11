using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Hotel.FrontOffice.Models
{
    public class Reservation
    {
        [Key]
        public int IdReservation { get; set; }

        public string Reference { get; set; } = "";

        public string ClientId { get; set; } = "";

        public int IdChambre { get; set; }

        public DateTime DateReservation { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateArrivee { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateDepart { get; set; }

        [Range(1, 4)]
        public int NombrePersonnes { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }

        public string Statut { get; set; } = "En attente";

        public string QrCode { get; set; } = "";
    }
}