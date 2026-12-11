using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Models;
using Hotel.FrontOffice.Services;

namespace Hotel.FrontOffice.Controllers
{
    public class ChambresController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly TarifService _tarifService;

        private readonly DisponibiliteService _disponibiliteService;

        public ChambresController(
            ApplicationDbContext context,
            TarifService tarifService,
            DisponibiliteService disponibiliteService)
        {
            _context = context;
            _tarifService = tarifService;
            _disponibiliteService = disponibiliteService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            DateTime? dateArrivee,
            DateTime? dateDepart,
            int? nombrePersonnes,
            string? type,
            decimal? prixMax,
            string? tri,
            int page = 1)
        {
            const int pageSize = 6;

            DateTime arrivee =
                dateArrivee?.Date ?? DateTime.Today;

            DateTime depart =
                dateDepart?.Date ??
                (arrivee < DateTime.MaxValue.Date
                    ? arrivee.AddDays(1)
                    : arrivee);

            int personnes = nombrePersonnes ?? 1;

            ViewBag.DateArrivee =
                arrivee.ToString("yyyy-MM-dd");

            ViewBag.DateDepart =
                depart.ToString("yyyy-MM-dd");

            ViewBag.NombrePersonnes = personnes;

            ViewBag.TypeSelectionne = type;

            ViewBag.PrixMax = prixMax;

            ViewBag.Tri = tri;

            ViewBag.Types = await _context.TypesChambres
                .AsNoTracking()
                .Select(t => t.Nom)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            if (!ModelState.IsValid ||
                arrivee < DateTime.Today ||
                depart <= arrivee ||
                personnes < 1 ||
                personnes > 4 ||
                prixMax < 0 ||
                (depart - arrivee).Days > 365)
            {
                ViewBag.Erreur =
                    "Veuillez vérifier les critères de recherche.";

                ViewBag.NombreResultats = 0;

                return View(
                    PaginatedList<Chambre>.Create(
                        new List<Chambre>(),
                        1,
                        pageSize));
            }

            var chambres =
                await _disponibiliteService.RechercherAsync(
                    arrivee,
                    depart,
                    personnes);

            if (!string.IsNullOrWhiteSpace(type))
            {
                chambres = chambres
                    .Where(c => c.TypeChambre == type)
                    .ToList();
            }

            int nombreNuits =
                (depart - arrivee).Days;

            foreach (var chambre in chambres)
            {
                decimal montantTotal =
                    await _tarifService.CalculerMontantAsync(
                        chambre,
                        arrivee,
                        depart);

                chambre.PrixParNuit =
                    montantTotal / nombreNuits;
            }

            chambres = chambres
                .Where(c => c.PrixParNuit > 0)
                .ToList();

            if (prixMax.HasValue)
            {
                chambres = chambres
                    .Where(c =>
                        c.PrixParNuit <= prixMax.Value)
                    .ToList();
            }

            chambres = tri switch
            {
                "prix-desc" => chambres
                    .OrderByDescending(c => c.PrixParNuit)
                    .ThenBy(c => c.Numero)
                    .ThenBy(c => c.IdChambre)
                    .ToList(),

                "capacite" => chambres
                    .OrderByDescending(c => c.Capacite)
                    .ThenBy(c => c.Numero)
                    .ThenBy(c => c.IdChambre)
                    .ToList(),

                _ => chambres
                    .OrderBy(c => c.PrixParNuit)
                    .ThenBy(c => c.Numero)
                    .ThenBy(c => c.IdChambre)
                    .ToList()
            };

            ViewBag.NombreResultats = chambres.Count;

            ViewBag.NombreNuits = nombreNuits;

            var resultat =
                PaginatedList<Chambre>.Create(
                    chambres,
                    page,
                    pageSize);

            return View(resultat);
        }
    }
}