using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Services;
using System.IO;
using Microsoft.Win32;
using System.Net;

namespace Hotel.BackOffice.Views
{
    public partial class ReservationsView : UserControl
    {
        private readonly ReservationRepository _repository = new();

        private readonly Pagination<Reservation> _pagination;

        private bool _operationEnCours = false;

        private string _recherche = "";
        private string _statut = "Tous";

        private DateTime? _debut;
        private DateTime? _fin;

        public ReservationsView()
        {
            InitializeComponent();

            _pagination = new Pagination<Reservation>(
                GridReservations,
                TxtPagination,
                BtnPrecedent,
                BtnSuivant);

            Loaded += async (s, e) =>
                await ExecuterAsync(
                    () => ChargerReservations());

            BtnActualiser.Click += async (s, e) =>
            {
                await ExecuterAsync(async () =>
                {
                    TxtRecherche.Clear();
                    CmbStatut.SelectedIndex = 0;
                    DpDebut.SelectedDate = null;
                    DpFin.SelectedDate = null;

                    _recherche = "";
                    _statut = "Tous";
                    _debut = null;
                    _fin = null;

                    await ChargerReservations();
                });
            };

            BtnAjouter.Click += Ajouter_Click;
            BtnModifier.Click += Modifier_Click;
            BtnRechercher.Click += Rechercher_Click;
            BtnDetails.Click += Details_Click;
            BtnConfirmer.Click += Confirmer_Click;
            BtnAnnuler.Click += Annuler_Click;
            BtnPdf.Click += ExporterPdf_Click;
        }

        // GESTION DES OPERATIONS

        private async Task ExecuterAsync(
            Func<Task> operation)
        {
            if (_operationEnCours)
                return;

            _operationEnCours = true;
            IsEnabled = false;

            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _operationEnCours = false;
                IsEnabled = true;
            }
        }

        // AFFICHER LES RESERVATIONS

        private async Task ChargerReservations(
            bool premierePage = true)
        {
            var reservations =
                await _repository.GetAllAsync();

            var resultat = reservations.Where(r =>
                (
                    (r.Reference ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (r.NomClient ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (r.EmailClient ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (r.NumeroChambre ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (r.TypeChambre ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)
                )
                &&
                (
                    _statut == "Tous"
                    || r.Statut == _statut
                )
                &&
                (
                    !_debut.HasValue
                    || r.DateDepart.Date > _debut.Value.Date
                )
                &&
                (
                    !_fin.HasValue
                    || r.DateArrivee.Date <= _fin.Value.Date
                )
            )
            .OrderByDescending(r => r.DateReservation)
            .ThenByDescending(r => r.IdReservation)
            .ToList();

            _pagination.Charger(
                resultat,
                premierePage);

            TxtNombreReservations.Text =
                $"{resultat.Count} réservation(s) trouvée(s)";
        }

        // AJOUTER UNE RESERVATION

        private async void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            var formulaire = new ReservationForm();

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.AjouterAsync(
                        formulaire.Reservation);

                    MessageBox.Show(
                        "Réservation ajoutée avec succès.");

                    await ChargerReservations(false);
                });
            }
        }

        // MODIFIER UNE RESERVATION

        private async void Modifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridReservations.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            if (reservation.Statut != "En attente")
            {
                MessageBox.Show(
                    "Seules les réservations en attente " +
                    "peuvent être modifiées.");

                return;
            }

            if (reservation.DateArrivee.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Cette réservation ne peut plus être modifiée.");

                return;
            }

            var formulaire =
                new ReservationForm(reservation);

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.ModifierAsync(
                        formulaire.Reservation);

                    MessageBox.Show(
                        "Réservation modifiée avec succès.");

                    await ChargerReservations(false);
                });
            }
        }

        // RECHERCHER ET FILTRER

        private async void Rechercher_Click(
            object sender, RoutedEventArgs e)
        {
            DateTime? debut = DpDebut.SelectedDate;
            DateTime? fin = DpFin.SelectedDate;

            if (debut.HasValue && fin.HasValue
                && fin.Value.Date < debut.Value.Date)
            {
                MessageBox.Show(
                    "La date de fin doit être après " +
                    "ou égale à la date de début.");

                return;
            }

            await ExecuterAsync(async () =>
            {
                _recherche = TxtRecherche.Text.Trim();

                _statut =
                    (CmbStatut.SelectedItem as ComboBoxItem)
                    ?.Content?.ToString()
                    ?? "Tous";

                _debut = debut;
                _fin = fin;

                await ChargerReservations();
            });
        }

        // AFFICHER LES DETAILS

        private void Details_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridReservations.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            string details =
                $"Référence : {reservation.Reference}\n\n" +

                $"Client : {reservation.NomClient}\n" +

                $"Email : {reservation.EmailClient}\n\n" +

                $"Chambre : {reservation.NumeroChambre}\n" +

                $"Type : {reservation.TypeChambre}\n\n" +

                $"Date de réservation : " +
                $"{reservation.DateReservation:dd/MM/yyyy}\n" +

                $"Date d'arrivée : " +
                $"{reservation.DateArrivee:dd/MM/yyyy}\n" +

                $"Date de départ : " +
                $"{reservation.DateDepart:dd/MM/yyyy}\n\n" +

                $"Nombre de nuits : " +
                $"{reservation.NombreNuits}\n" +

                $"Nombre de personnes : " +
                $"{reservation.NombrePersonnes}\n\n" +

                $"Montant total : " +
                $"{reservation.MontantTotal:N2} DH\n\n" +

                $"Statut : {reservation.Statut}";

            MessageBox.Show(
                details,
                "Détails de la réservation",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // CONFIRMER UNE RESERVATION

        private async void Confirmer_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridReservations.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            if (reservation.Statut != "En attente")
            {
                MessageBox.Show(
                    "Seules les réservations en attente " +
                    "peuvent être confirmées.");

                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous confirmer cette réservation ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            await ExecuterAsync(async () =>
            {
                await _repository.ConfirmerAsync(
                    reservation.IdReservation);

                bool emailEnvoye =
                    await EnvoyerNotificationAsync(
                        reservation.IdReservation,
                        false);

                MessageBox.Show(
                    emailEnvoye
                    ? "Réservation confirmée avec succès.\n" +
                      "Email et bon PDF envoyés au client."
                    : "Réservation confirmée avec succès.\n" +
                      "Cependant, la notification par email " +
                      "n'a pas pu être envoyée.",
                    "Confirmation",
                    MessageBoxButton.OK,
                    emailEnvoye
                        ? MessageBoxImage.Information
                        : MessageBoxImage.Warning);

                await ChargerReservations(false);
            });
        }

        // ANNULER UNE RESERVATION

        private async void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridReservations.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            if (reservation.Statut == "Annulée")
            {
                MessageBox.Show(
                    "Cette réservation est déjà annulée.");

                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous vraiment annuler cette réservation ?",
                "Annulation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;

            await ExecuterAsync(async () =>
            {
                await _repository.AnnulerAsync(
                    reservation.IdReservation);

                bool emailEnvoye =
                    await EnvoyerNotificationAsync(
                        reservation.IdReservation,
                        true);

                MessageBox.Show(
                    emailEnvoye
                    ? "Réservation annulée avec succès.\n" +
                      "Email d'annulation envoyé au client."
                    : "Réservation annulée avec succès.\n" +
                      "Cependant, la notification par email " +
                      "n'a pas pu être envoyée.",
                    "Annulation",
                    MessageBoxButton.OK,
                    emailEnvoye
                        ? MessageBoxImage.Information
                        : MessageBoxImage.Warning);

                await ChargerReservations(false);
            });
        }

        // EXPORTER LE BON PDF

        private async void ExporterPdf_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridReservations.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            if (reservation.Statut != "Confirmée")
            {
                MessageBox.Show(
                    "La réservation doit être confirmée.");

                return;
            }

            var dialogue = new SaveFileDialog
            {
                Filter = "Document PDF (*.pdf)|*.pdf",
                FileName = "Bon_" + reservation.Reference,
                DefaultExt = ".pdf",
                AddExtension = true
            };

            if (dialogue.ShowDialog() != true)
                return;

            await ExecuterAsync(async () =>
            {
                var reservations =
                    await _repository.GetAllAsync();

                var reservationActuelle =
                    reservations.FirstOrDefault(r =>
                        r.IdReservation ==
                        reservation.IdReservation);

                if (reservationActuelle == null ||
                    reservationActuelle.Statut != "Confirmée")
                {
                    MessageBox.Show(
                        "Cette réservation n'est plus confirmée.");

                    return;
                }

                var service = new PdfService();

                byte[] pdf = await Task.Run(
                    () => service.GenererBonReservation(
                        reservationActuelle));

                await File.WriteAllBytesAsync(
                    dialogue.FileName, pdf);

                MessageBox.Show(
                    "Bon de réservation généré avec succès.");
            });
        }

        // ENVOYER UNE NOTIFICATION PAR EMAIL

        private async Task<bool> EnvoyerNotificationAsync(
            int idReservation,
            bool annulation)
        {
            try
            {
                var reservations =
                    await _repository.GetAllAsync();

                var reservation =
                    reservations.FirstOrDefault(r =>
                        r.IdReservation == idReservation);

                if (reservation == null)
                    return false;

                string statutAttendu = annulation
                    ? "Annulée"
                    : "Confirmée";

                if (reservation.Statut != statutAttendu)
                    return false;

                if (string.IsNullOrWhiteSpace(
                    reservation.EmailClient))
                {
                    return false;
                }

                string nomClient =
                    WebUtility.HtmlEncode(
                        reservation.NomClient);

                string reference =
                    WebUtility.HtmlEncode(
                        reservation.Reference);

                string numeroChambre =
                    WebUtility.HtmlEncode(
                        reservation.NumeroChambre);

                string typeChambre =
                    WebUtility.HtmlEncode(
                        reservation.TypeChambre);

                string statut =
                    WebUtility.HtmlEncode(
                        reservation.Statut);

                string sujet = annulation
                    ? "Annulation de votre réservation"
                    : "Confirmation de votre réservation";

                string titre = annulation
                    ? "Réservation annulée"
                    : "Réservation confirmée";

                string couleur = annulation
                    ? "#B91C1C"
                    : "#123D32";

                string message = annulation
                    ? "Nous vous informons que votre réservation a été annulée."
                    : "Nous avons le plaisir de vous informer que votre réservation est confirmée. Vous trouverez votre bon de réservation avec QR code en pièce jointe.";

                string contenuHtml = $@"

                <div style='font-family:Arial,sans-serif;
                            max-width:600px;
                            margin:auto;
                            background:#F7F3EA;
                            padding:25px;'>

                    <div style='background:#123D32;
                                padding:25px;
                                text-align:center;'>

                        <h1 style='color:#C6A66B;'>
                            HOTEL MANAGEMENT
                        </h1>

                    </div>

                    <div style='background:white;
                                padding:25px;'>

                        <h2 style='color:{couleur};'>
                            {titre}
                        </h2>

                        <p>Bonjour {nomClient},</p>

                        <p>{message}</p>

                        <hr />

                        <h3 style='color:#123D32;'>
                            Détails de votre réservation
                        </h3>

                        <p>
                            <strong>Référence :</strong>
                            {reference}
                        </p>

                        <p>
                            <strong>Numéro de chambre :</strong>
                            {numeroChambre}
                        </p>

                        <p>
                            <strong>Type de chambre :</strong>
                            {typeChambre}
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
                            <strong>Nombre de nuits :</strong>
                            {reservation.NombreNuits}
                        </p>

                        <p>
                            <strong>Nombre de personnes :</strong>
                            {reservation.NombrePersonnes}
                        </p>

                        <p>
                            <strong>Statut :</strong>
                            {statut}
                        </p>

                        <div style='background:#F7F3EA;
                                    padding:15px;'>

                            <h3 style='color:#123D32;'>
                                Montant total :
                                {reservation.MontantTotal:N2} DH
                            </h3>

                        </div>

                        <p>Merci pour votre confiance.</p>

                        <p>
                            Cordialement,<br />
                            L'équipe Hotel Management
                        </p>

                    </div>

                    <div style='text-align:center;
                                padding:15px;
                                color:#777;'>

                        Hotel Management - Notification automatique

                    </div>

                </div>";

                byte[]? fichierPdf = null;

                if (!annulation)
                {
                    var pdfService = new PdfService();

                    fichierPdf = await Task.Run(
                        () => pdfService.GenererBonReservation(
                            reservation));
                }

                var emailService = new EmailService();

                await emailService.EnvoyerEmailAsync(
                    reservation.EmailClient,
                    sujet,
                    contenuHtml,
                    fichierPdf,
                    "Bon_" + reservation.Reference + ".pdf");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Erreur de notification pour la réservation {0} : {1}",
                    idReservation,
                    ex.GetType().Name);

                return false;
            }
        }
    }
}