using System.ComponentModel.DataAnnotations;

namespace Hotel.FrontOffice.Models
{
    public class TypeChambre
    {
        [Key]
        public int IdTypeChambre { get; set; }

        public string Nom { get; set; } = "";

        public string Description { get; set; } = "";

        public int Capacite { get; set; }
    }
}