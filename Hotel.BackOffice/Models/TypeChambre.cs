namespace Hotel.BackOffice.Models
{
    public class TypeChambre
    {
        public int IdTypeChambre { get; set; }

        public string Nom { get; set; } = "";

        public string Description { get; set; } = "";

        public int Capacite { get; set; }
    }
}