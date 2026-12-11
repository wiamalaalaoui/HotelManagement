using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.FrontOffice.Services
{
    public class TarifService
    {
        private readonly ApplicationDbContext _context;

        public TarifService(ApplicationDbContext context)
        {
            _context = context;
        }

        // RECUPERER LE PRIX POUR UNE DATE

        public async Task<decimal> GetPrixParNuitAsync(
            Chambre chambre,
            DateTime date)
        {
            if (chambre.IdTypeChambre == null)
                return chambre.PrixParNuit;

            var tarif = await _context.Tarifs
                .AsNoTracking()
                .Where(t =>
                    t.IdTypeChambre == chambre.IdTypeChambre &&
                    t.DateDebut.Date <= date.Date &&
                    t.DateFin.Date >= date.Date)
                .OrderByDescending(t => t.DateDebut)
                .ThenByDescending(t => t.IdTarif)
                .FirstOrDefaultAsync();

            return tarif?.PrixParNuit
                ?? chambre.PrixParNuit;
        }

        // CALCULER LE MONTANT TOTAL DU SEJOUR

        public async Task<decimal> CalculerMontantAsync(
            Chambre chambre,
            DateTime dateArrivee,
            DateTime dateDepart)
        {
            if (dateDepart.Date <= dateArrivee.Date)
                throw new ArgumentException(
                    "Les dates du séjour sont invalides.");

            var tarifs = await _context.Tarifs
                .AsNoTracking()
                .Where(t =>
                    t.IdTypeChambre == chambre.IdTypeChambre &&
                    t.DateDebut.Date < dateDepart.Date &&
                    t.DateFin.Date >= dateArrivee.Date)
                .OrderByDescending(t => t.DateDebut)
                .ThenByDescending(t => t.IdTarif)
                .ToListAsync();

            decimal montantTotal = 0;

            for (DateTime date = dateArrivee.Date;
                 date < dateDepart.Date;
                 date = date.AddDays(1))
            {
                var tarif = tarifs.FirstOrDefault(t =>
                    t.DateDebut.Date <= date &&
                    t.DateFin.Date >= date);

                montantTotal += tarif?.PrixParNuit
                    ?? chambre.PrixParNuit;
            }

            return montantTotal;
        }
    }
}