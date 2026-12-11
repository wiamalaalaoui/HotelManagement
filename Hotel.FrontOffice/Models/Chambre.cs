using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.FrontOffice.Models
{
    public class Chambre
    {
        [Key]
        public int IdChambre { get; set; }

        public string Numero { get; set; } = "";

        public int Etage { get; set; }

        public int Capacite { get; set; }

        public string Description { get; set; } = "";

        public string Statut { get; set; } = "Disponible";

        public string TypeChambre { get; set; } = "";

        public int? IdTypeChambre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixParNuit { get; set; }

        public string ImageUrl { get; set; } = "";
    }
}