using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.FrontOffice.Services
{
    public class DisponibiliteService
    {
        private readonly ApplicationDbContext _context;

        public DisponibiliteService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // VERIFIER UNE CHAMBRE

        public async Task<bool> EstDisponibleAsync(
            int idChambre,
            DateTime dateArrivee,
            DateTime dateDepart,
            int nombrePersonnes)
        {
            dateArrivee = dateArrivee.Date;
            dateDepart = dateDepart.Date;

            if (dateArrivee < DateTime.Today ||
                dateDepart <= dateArrivee ||
                nombrePersonnes < 1)
            {
                return false;
            }

            var chambre = await _context.Chambres
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdChambre == idChambre &&
                    c.Statut == "Disponible" &&
                    c.Capacite >= nombrePersonnes);

            if (chambre == null)
                return false;

            bool estReservee =
                await _context.Reservations.AnyAsync(r =>
                    r.IdChambre == idChambre &&
                    (r.Statut == "En attente" ||
                     r.Statut == "Confirmée") &&
                    r.DateArrivee < dateDepart &&
                    r.DateDepart > dateArrivee);

            return !estReservee;
        }

        // RECHERCHER LES CHAMBRES DISPONIBLES

        public async Task<List<Chambre>>
            RechercherAsync(
                DateTime dateArrivee,
                DateTime dateDepart,
                int nombrePersonnes)
        {
            dateArrivee = dateArrivee.Date;
            dateDepart = dateDepart.Date;

            if (dateArrivee < DateTime.Today ||
                dateDepart <= dateArrivee ||
                nombrePersonnes < 1)
            {
                return new List<Chambre>();
            }

            return await _context.Chambres
                .AsNoTracking()
                .Where(c =>
                    c.Statut == "Disponible" &&
                    c.Capacite >= nombrePersonnes &&
                    !_context.Reservations.Any(r =>
                        r.IdChambre == c.IdChambre &&
                        (r.Statut == "En attente" ||
                         r.Statut == "Confirmée") &&
                        r.DateArrivee < dateDepart &&
                        r.DateDepart > dateArrivee))
                .OrderBy(c => c.PrixParNuit)
                .ThenBy(c => c.Numero)
                .ToListAsync();
        }
    }
}