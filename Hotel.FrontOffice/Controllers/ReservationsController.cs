using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Hotel.FrontOffice.Models;
using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Services;
using System.Security.Claims;
using System.Data;
using System.Net;

namespace Hotel.FrontOffice.Controllers
{
    [Authorize(Policy = "ClientActif")]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly TarifService _tarifService;
        private readonly DisponibiliteService _disponibiliteService;
        private readonly ILogger<ReservationsController> _logger;

        public ReservationsController(
            ApplicationDbContext context,
            EmailService emailService,
            TarifService tarifService,
            DisponibiliteService disponibiliteService,
            ILogger<ReservationsController> logger)
        {
            _context = context;
            _emailService = emailService;
            _tarifService = tarifService;
            _disponibiliteService = disponibiliteService;
            _logger = logger;
        }

        // HISTORIQUE DES RESERVATIONS

        public async Task<IActionResult> Index()
        {
            var clientId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(clientId))
            {
                return Challenge();
            }

            var reservations = await
                (from r in _context.Reservations
                 join c in _context.Chambres
                     on r.IdChambre equals c.IdChambre
                     into chambres
                 from chambre in chambres.DefaultIfEmpty()
                 where r.ClientId == clientId
                 orderby r.DateReservation descending
                 select new ReservationViewModel
                 {
                     Reservation = r,

                     NumeroChambre = chambre != null
                         ? chambre.Numero
                         : "Non renseigné",

                     TypeChambre = chambre != null
                         ? chambre.TypeChambre
                         : "Chambre non renseignée",

                     ImageUrl = chambre != null
                         ? chambre.ImageUrl
                         : "",

                     PeutAnnuler =
                         r.Statut == "En attente" &&
                         r.DateArrivee.Date >= DateTime.Today &&
                         !_context.Paiements.Any(p =>
                             p.IdReservation == r.IdReservation)
                 }).ToListAsync();

            return View(reservations);
        }

        // AFFICHAGE DU FORMULAIRE

        [HttpGet]
        public async Task<IActionResult> Create(
    int id,
    DateTime? dateArrivee,
    DateTime? dateDepart,
    int? nombrePersonnes)
        {
            var chambre = await _context.Chambres
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdChambre == id &&
                    c.Statut == "Disponible");

            if (chambre == null)
            {
                return NotFound();
            }

            DateTime arrivee =
                dateArrivee?.Date ?? DateTime.Today;

            if (arrivee < DateTime.Today ||
                arrivee >= DateTime.MaxValue.Date)
            {
                arrivee = DateTime.Today;
            }

            DateTime depart =
                dateDepart?.Date ?? arrivee.AddDays(1);

            if (depart <= arrivee ||
                (depart - arrivee).Days > 365)
            {
                depart = arrivee.AddDays(1);
            }

            int personnes = Math.Clamp(
                nombrePersonnes ?? 1,
                1,
                Math.Max(1, Math.Min(chambre.Capacite, 4)));

            await PreparerVueAsync(
                chambre,
                arrivee);

            var reservation = new Reservation
            {
                IdChambre = id,

                DateArrivee = arrivee,

                DateDepart = depart,

                NombrePersonnes = personnes
            };

            return View(reservation);
        }

        // CREATION D'UNE RESERVATION

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("IdChambre,DateArrivee,DateDepart,NombrePersonnes")]
            Reservation reservation)
        {
            var clientId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(clientId))
            {
                return Challenge();
            }

            reservation.DateArrivee =
                reservation.DateArrivee.Date;

            reservation.DateDepart =
                reservation.DateDepart.Date;

            var chambre = await _context.Chambres
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdChambre == reservation.IdChambre);

            if (chambre == null)
            {
                return NotFound();
            }

            await PreparerVueAsync(
                chambre,
                reservation.DateArrivee);

            if (reservation.DateArrivee < DateTime.Today)
            {
                ModelState.AddModelError(
                    "DateArrivee",
                    "La date d'arrivée ne peut pas être passée.");
            }

            if (reservation.DateDepart <=
                reservation.DateArrivee)
            {
                ModelState.AddModelError(
                    "DateDepart",
                    "La date de départ doit être après la date d'arrivée.");
            }

            if ((reservation.DateDepart -
                 reservation.DateArrivee).Days > 365)
            {
                ModelState.AddModelError(
                    "DateDepart",
                    "La durée maximale est de 365 nuits.");
            }

            if (reservation.NombrePersonnes < 1)
            {
                ModelState.AddModelError(
                    "NombrePersonnes",
                    "Le nombre de personnes doit être supérieur à zéro.");
            }

            if (reservation.NombrePersonnes >
                chambre.Capacite)
            {
                ModelState.AddModelError(
                    "NombrePersonnes",
                    "Le nombre de personnes dépasse la capacité de la chambre.");
            }

            if (chambre.Statut != "Disponible")
            {
                ModelState.AddModelError(
                    "",
                    "Cette chambre est actuellement indisponible.");
            }

            if (!ModelState.IsValid)
            {
                return View(reservation);
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                chambre = await _context.Chambres
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.IdChambre == reservation.IdChambre);

                if (chambre == null)
                {
                    return NotFound();
                }

                bool clientActif = await _context.Clients
                    .AnyAsync(c =>
                        c.UtilisateurId == clientId &&
                        c.EstActif);

                if (!clientActif)
                {
                    await transaction.RollbackAsync();

                    return Forbid();
                }

                bool disponible =
                    await _disponibiliteService.EstDisponibleAsync(
                        reservation.IdChambre,
                        reservation.DateArrivee,
                        reservation.DateDepart,
                        reservation.NombrePersonnes);

                if (!disponible)
                {
                    await transaction.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "Cette chambre n'est plus disponible pour la période sélectionnée.");

                    return View(reservation);
                }

                decimal montantTotal =
                    await _tarifService.CalculerMontantAsync(
                        chambre,
                        reservation.DateArrivee,
                        reservation.DateDepart);

                if (montantTotal <= 0)
                {
                    await transaction.RollbackAsync();

                    ModelState.AddModelError(
                        "",
                        "Le tarif de cette chambre est invalide.");

                    return View(reservation);
                }

                reservation.MontantTotal = montantTotal;

                reservation.ClientId = clientId;

                reservation.Reference =
                    "RES-" +
                    Guid.NewGuid()
                        .ToString("N")
                        .ToUpperInvariant();

                reservation.DateReservation = DateTime.Now;

                reservation.Statut = "En attente";

                reservation.QrCode = "";

                _context.Reservations.Add(reservation);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erreur lors de la création d'une réservation.");

                _context.ChangeTracker.Clear();

                ModelState.AddModelError(
                    "",
                    "Impossible d'enregistrer la réservation. Veuillez réessayer.");

                return View(reservation);
            }

            await EnvoyerNotificationAsync(
                reservation,
                chambre,
                false);

            return RedirectToAction(nameof(Index));
        }

        // CALCUL DYNAMIQUE DU PRIX

        [HttpGet]
        public async Task<IActionResult> CalculerPrix(
            int idChambre,
            DateTime dateArrivee,
            DateTime dateDepart,
            int nombrePersonnes = 1)
        {
            dateArrivee = dateArrivee.Date;
            dateDepart = dateDepart.Date;

            if (!ModelState.IsValid ||
                dateArrivee < DateTime.Today ||
                dateDepart <= dateArrivee ||
                nombrePersonnes < 1 ||
                nombrePersonnes > 4 ||
                (dateDepart - dateArrivee).Days > 365)
            {
                return Json(new
                {
                    disponible = false,
                    message = "Veuillez vérifier les dates et le nombre de personnes."
                });
            }

            var chambre = await _context.Chambres
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdChambre == idChambre);

            if (chambre == null)
            {
                return Json(new
                {
                    disponible = false,
                    message = "Chambre introuvable."
                });
            }

            bool disponible =
                await _disponibiliteService.EstDisponibleAsync(
                    idChambre,
                    dateArrivee,
                    dateDepart,
                    nombrePersonnes);

            if (!disponible)
            {
                return Json(new
                {
                    disponible = false,
                    message = "Cette chambre n'est pas disponible pour les dates ou le nombre de personnes sélectionnés."
                });
            }

            decimal montant =
                await _tarifService.CalculerMontantAsync(
                    chambre,
                    dateArrivee,
                    dateDepart);

            if (montant <= 0)
            {
                return Json(new
                {
                    disponible = false,
                    message = "Tarif indisponible."
                });
            }

            int nombreNuits =
                (dateDepart - dateArrivee).Days;

            return Json(new
            {
                disponible = true,
                nombreNuits = nombreNuits,
                montantTotal = montant,
                prixMoyen = montant / nombreNuits
            });
        }

        // ANNULATION D'UNE RESERVATION

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var clientId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(clientId))
            {
                return Challenge();
            }

            Reservation? reservation = null;

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                reservation = await _context.Reservations
                    .FirstOrDefaultAsync(r =>
                        r.IdReservation == id &&
                        r.ClientId == clientId);

                if (reservation == null)
                {
                    return NotFound();
                }

                bool paiementExiste =
                    await _context.Paiements.AnyAsync(p =>
                        p.IdReservation == id);

                if (reservation.Statut != "En attente" ||
                    reservation.DateArrivee.Date < DateTime.Today ||
                    paiementExiste)
                {
                    return BadRequest(
                        "Cette réservation ne peut pas être annulée.");
                }

                reservation.Statut = "Annulée";

                reservation.QrCode = "";

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erreur lors de l'annulation.");

                _context.ChangeTracker.Clear();

                return StatusCode(
                    500,
                    "Impossible d'annuler la réservation.");
            }

            if (reservation != null)
            {
                var chambre = await _context.Chambres
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.IdChambre == reservation.IdChambre);

                await EnvoyerNotificationAsync(
                    reservation,
                    chambre,
                    true);
            }

            return RedirectToAction(nameof(Index));
        }

        // TELECHARGEMENT DU BON PDF

        [HttpGet]
        public async Task<IActionResult> TelechargerPdf(int id)
        {
            var clientId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(clientId))
            {
                return Challenge();
            }

            var reservation = await _context.Reservations
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.IdReservation == id &&
                    r.ClientId == clientId);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Statut != "Confirmée")
            {
                return BadRequest(
                    "La réservation doit être confirmée.");
            }

            var chambre = await _context.Chambres
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.IdChambre == reservation.IdChambre);

            if (chambre == null)
            {
                return NotFound("Chambre introuvable.");
            }

            var utilisateur = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Id == clientId);

            if (utilisateur == null)
            {
                return NotFound();
            }

            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.UtilisateurId == clientId);

            string nomClient = client != null
                ? client.Nom + " " + client.Prenom
                : utilisateur.UserName ?? "Client";

            string emailClient =
                utilisateur.Email ?? "";

            var pdfService = new PdfService();

            byte[] pdf =
                pdfService.GenererBonReservation(
                    reservation,
                    nomClient,
                    emailClient,
                    chambre.Numero,
                    chambre.TypeChambre);

            return File(
                pdf,
                "application/pdf",
                "Bon_" + reservation.Reference + ".pdf");
        }

        // PREPARATION DES INFORMATIONS DE LA CHAMBRE

        private async Task PreparerVueAsync(
            Chambre chambre,
            DateTime date)
        {
            ViewBag.PrixParNuit =
                await _tarifService.GetPrixParNuitAsync(
                    chambre,
                    date);

            ViewBag.NumeroChambre = chambre.Numero;

            ViewBag.TypeChambre = chambre.TypeChambre;

            ViewBag.Capacite = chambre.Capacite;

            ViewBag.ImageUrl =
                string.IsNullOrWhiteSpace(chambre.ImageUrl)
                    ? "/images/simple.jpg"
                    : chambre.ImageUrl;
        }

        // ENVOI DES NOTIFICATIONS PAR EMAIL

        private async Task EnvoyerNotificationAsync(
            Reservation reservation,
            Chambre? chambre,
            bool annulation)
        {
            try
            {
                var utilisateur = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u =>
                        u.Id == reservation.ClientId);

                if (utilisateur == null ||
                    !utilisateur.EmailConfirmed ||
                    string.IsNullOrWhiteSpace(utilisateur.Email))
                {
                    return;
                }

                string reference =
                    WebUtility.HtmlEncode(
                        reservation.Reference);

                string numeroChambre =
                    WebUtility.HtmlEncode(
                        chambre?.Numero ?? "Non renseigné");

                string typeChambre =
                    WebUtility.HtmlEncode(
                        chambre?.TypeChambre ?? "");

                string statut =
                    WebUtility.HtmlEncode(
                        reservation.Statut);

                string sujet = annulation
                    ? "Annulation de votre réservation"
                    : "Votre demande de réservation";

                string titre = annulation
                    ? "Réservation annulée"
                    : "Demande de réservation reçue";

                string message = annulation
                    ? "Votre réservation a bien été annulée."
                    : "Votre demande a été enregistrée. Elle est en attente de confirmation par notre équipe.";

                string contenuHtml = $@"
                    <div style='font-family:Arial;
                                background:#F7F3EA;
                                padding:30px;'>

                        <div style='background:#123D32;
                                    color:white;
                                    padding:25px;
                                    text-align:center;'>

                            <h1>Hotel Management</h1>

                            <h2 style='color:#C6A66B;'>
                                {titre}
                            </h2>

                        </div>

                        <div style='background:white;
                                    padding:25px;'>

                            <p>Bonjour,</p>

                            <p>{message}</p>

                            <hr>

                            <p>
                                <strong>Référence :</strong>
                                {reference}
                            </p>

                            <p>
                                <strong>Chambre :</strong>
                                {numeroChambre} - {typeChambre}
                            </p>

                            <p>
                                <strong>Date d'arrivée :</strong>
                                {reservation.DateArrivee:dd/MM/yyyy}
                            </p>

                            <p>
                                <strong>Date de départ :</strong>
                                {reservation.DateDepart:dd/MM/yyyy}
                            </p>

                            <p>
                                <strong>Nombre de personnes :</strong>
                                {reservation.NombrePersonnes}
                            </p>

                            <p>
                                <strong>Montant total :</strong>
                                {reservation.MontantTotal:N2} DH
                            </p>

                            <p>
                                <strong>Statut :</strong>
                                {statut}
                            </p>

                            <hr>

                            <p>
                                Merci pour votre confiance.
                            </p>

                            <p>
                                L'équipe Hotel Management
                            </p>

                        </div>

                    </div>";

                await _emailService.EnvoyerEmailAsync(
                    utilisateur.Email,
                    sujet,
                    contenuHtml);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Impossible d'envoyer la notification de réservation.");
            }
        }
    }
}