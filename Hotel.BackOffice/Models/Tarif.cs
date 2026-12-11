using System;

namespace Hotel.BackOffice.Models
{
    public class Tarif
    {
        public int IdTarif { get; set; }

        public int IdTypeChambre { get; set; }

        public string NomType { get; set; } = "";

        public decimal PrixParNuit { get; set; }

        public DateTime DateDebut { get; set; }

        public DateTime DateFin { get; set; }
    }
}