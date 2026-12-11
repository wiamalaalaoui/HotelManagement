using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.FrontOffice.Models
{
    public class Paiement
    {
        [Key]
        public int IdPaiement { get; set; }

        public int IdReservation { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; } = DateTime.Now;

        public string ModePaiement { get; set; } = "";

        public string Reference { get; set; } = "";

        public string Statut { get; set; } = "Validé";
    }
}