namespace Hotel.BackOffice.Models
{
    public class Chambre
    {
        public int IdChambre { get; set; }
        public string Numero { get; set; } = "";
        public int Etage { get; set; }
        public int Capacite { get; set; }
        public string Description { get; set; } = "";
        public string Statut { get; set; } = "";
        public string TypeChambre { get; set; } = "";
        public int? IdTypeChambre { get; set; }
        public decimal PrixParNuit { get; set; }
        public string ImageUrl { get; set; } = "";
    }
}