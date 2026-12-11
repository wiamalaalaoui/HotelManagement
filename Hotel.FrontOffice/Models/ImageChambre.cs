using System.ComponentModel.DataAnnotations;

namespace Hotel.FrontOffice.Models
{
    public class ImageChambre
    {
        [Key]
        public int IdImage { get; set; }

        public int IdChambre { get; set; }

        public string ImageUrl { get; set; } = "";

        public bool EstPrincipale { get; set; }
    }
}