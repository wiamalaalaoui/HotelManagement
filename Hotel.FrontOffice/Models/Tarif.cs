using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.FrontOffice.Models
{
    public class Tarif
    {
        [Key]
        public int IdTarif { get; set; }

        public int IdTypeChambre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixParNuit { get; set; }

        public DateTime DateDebut { get; set; }

        public DateTime DateFin { get; set; }
    }
}