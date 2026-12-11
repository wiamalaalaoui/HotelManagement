using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Services;

namespace Hotel.BackOffice.Views
{
    public partial class ReservationForm : Window
    {
        private readonly ClientRepository _clientRepository = new();

        private readonly ChambreRepository _chambreRepository = new();

        private readonly TarifService _tarifService = new();

        private readonly Reservation? _ancienneReservation;

        private bool _chargement = true;

        private bool _enregistrementEnCours = false;

        private int _numeroCalcul = 0;

        public Reservation Reservation { get; private set; }

        public ReservationForm(Reservation? reservation = null)
        {
            InitializeComponent();

            _ancienneReservation = reservation;

            Reservation = new Reservation();

            DpArrivee.SelectedDate = DateTime.Today;

            DpDepart.SelectedDate = DateTime.Today.AddDays(1);

            Loaded += ChargerDonnees;

            CmbChambre.SelectionChanged += async (s, e) =>
                await CalculerTotalAsync();

            DpArrivee.SelectedDateChanged += async (s, e) =>
                await CalculerTotalAsync();

            DpDepart.SelectedDateChanged += async (s, e) =>
                await CalculerTotalAsync();
        }

        // ==========================================
        // CHARGER LES CLIENTS ET LES CHAMBRES
        // ==========================================

        private async void ChargerDonnees(
            object sender, RoutedEventArgs e)
        {
            try
            {
                _chargement = true;

                var clients =
                    await _clientRepository.GetAllAsync();

                CmbClient.ItemsSource = clients
                    .Where(c =>
                        (c.EstActif &&
                         !string.IsNullOrWhiteSpace(c.UtilisateurId))
                        ||
                        (_ancienneReservation != null &&
                         c.UtilisateurId ==
                         _ancienneReservation.ClientId))
                    .ToList();

                var chambres =
                    await _chambreRepository.GetAllAsync();

                CmbChambre.ItemsSource = chambres
                    .Where(c =>
                        c.Statut == "Disponible"
                        ||
                        (_ancienneReservation != null &&
                         c.IdChambre ==
                         _ancienneReservation.IdChambre))
                    .ToList();

                if (_ancienneReservation != null)
                {
                    Reservation = new Reservation
                    {
                        IdReservation =
                            _ancienneReservation.IdReservation,

                        Reference =
                            _ancienneReservation.Reference,

                        ClientId =
                            _ancienneReservation.ClientId,

                        IdChambre =
                            _ancienneReservation.IdChambre,

                        DateReservation =
                            _ancienneReservation.DateReservation,

                        DateArrivee =
                            _ancienneReservation.DateArrivee,

                        DateDepart =
                            _ancienneReservation.DateDepart,

                        NombrePersonnes =
                            _ancienneReservation.NombrePersonnes,

                        MontantTotal =
                            _ancienneReservation.MontantTotal,

                        Statut =
                            _ancienneReservation.Statut,

                        QrCode =
                            _ancienneReservation.QrCode
                    };

                    TxtTitre.Text =
                        "Modifier une réservation";

                    CmbClient.SelectedValue =
                        Reservation.ClientId;

                    CmbClient.IsEnabled = false;

                    CmbChambre.SelectedValue =
                        Reservation.IdChambre;

                    DpArrivee.SelectedDate =
                        Reservation.DateArrivee;

                    DpDepart.SelectedDate =
                        Reservation.DateDepart;

                    TxtPersonnes.Text =
                        Reservation.NombrePersonnes.ToString();
                }
                else
                {
                    TxtPersonnes.Text = "1";
                }

                _chargement = false;

                await CalculerTotalAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement : " + ex.Message);

                Close();
            }
        }

        // ==========================================
        // OBTENIR LE MONTANT DU SEJOUR
        // ==========================================

        private async Task<decimal> ObtenirMontantAsync(
            Chambre chambre,
            DateTime arrivee,
            DateTime depart)
        {
            // CONSERVER L'ANCIEN PRIX
            // SI LE SEJOUR N'A PAS CHANGE

            if (_ancienneReservation != null &&
                chambre.IdChambre ==
                    _ancienneReservation.IdChambre &&
                arrivee.Date ==
                    _ancienneReservation.DateArrivee.Date &&
                depart.Date ==
                    _ancienneReservation.DateDepart.Date)
            {
                return _ancienneReservation.MontantTotal;
            }

            // CALCUL AVEC LES TARIFS SAISONNIERS

            return await _tarifService.CalculerMontantAsync(
                chambre,
                arrivee,
                depart);
        }

        // ==========================================
        // CALCULER LE MONTANT TOTAL
        // ==========================================

        private async Task CalculerTotalAsync()
        {
            if (_chargement || _enregistrementEnCours)
                return;

            int calculActuel = ++_numeroCalcul;

            if (CmbChambre.SelectedItem is not Chambre chambre
                || !DpArrivee.SelectedDate.HasValue
                || !DpDepart.SelectedDate.HasValue)
            {
                TxtPrix.Text = "0,00 DH";

                TxtNuits.Text = "0";

                TxtTotal.Text = "0,00 DH";

                Reservation.MontantTotal = 0;

                return;
            }

            DateTime arrivee =
                DpArrivee.SelectedDate.Value.Date;

            DateTime depart =
                DpDepart.SelectedDate.Value.Date;

            int nuits = (depart - arrivee).Days;

            if (nuits <= 0)
            {
                TxtPrix.Text = "0,00 DH";

                TxtNuits.Text = "0";

                TxtTotal.Text = "0,00 DH";

                Reservation.MontantTotal = 0;

                return;
            }

            TxtNuits.Text = nuits.ToString();

            TxtPrix.Text = "Calcul...";

            TxtTotal.Text = "Calcul...";

            try
            {
                decimal total =
                    await ObtenirMontantAsync(
                        chambre,
                        arrivee,
                        depart);

                if (calculActuel != _numeroCalcul || !IsLoaded)
                    return;

                decimal prixMoyen = total / nuits;

                TxtPrix.Text = $"{prixMoyen:N2} DH";

                TxtNuits.Text = nuits.ToString();

                TxtTotal.Text = $"{total:N2} DH";

                Reservation.MontantTotal = total;
            }
            catch (Exception ex)
            {
                if (calculActuel != _numeroCalcul || !IsLoaded)
                    return;

                TxtPrix.Text = "Indisponible";

                TxtTotal.Text = "Erreur de calcul";

                Reservation.MontantTotal = 0;

                System.Diagnostics.Trace.TraceWarning(
                    "Erreur de tarification : " + ex.Message);
            }
        }

        // ==========================================
        // ENREGISTRER LA RESERVATION
        // ==========================================

        private async void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (_chargement || _enregistrementEnCours)
                return;

            if (_ancienneReservation == null &&
                CmbClient.SelectedItem is not Client)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un client.");

                return;
            }

            if (CmbChambre.SelectedItem is not Chambre chambre)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une chambre.");

                return;
            }

            if (chambre.Statut != "Disponible")
            {
                MessageBox.Show(
                    "Cette chambre est actuellement indisponible.");

                return;
            }

            if (!DpArrivee.SelectedDate.HasValue
                || !DpDepart.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Veuillez sélectionner les dates.");

                return;
            }

            DateTime arrivee =
                DpArrivee.SelectedDate.Value.Date;

            DateTime depart =
                DpDepart.SelectedDate.Value.Date;

            if (arrivee < DateTime.Today)
            {
                MessageBox.Show(
                    "La date d'arrivée ne peut pas être passée.");

                return;
            }

            if (depart <= arrivee)
            {
                MessageBox.Show(
                    "La date de départ doit être après l'arrivée.");

                return;
            }

            if (!int.TryParse(
                    TxtPersonnes.Text,
                    out int personnes)
                || personnes < 1)
            {
                MessageBox.Show(
                    "Nombre de personnes invalide.");

                return;
            }

            if (personnes > chambre.Capacite)
            {
                MessageBox.Show(
                    $"Cette chambre accepte au maximum " +
                    $"{chambre.Capacite} personne(s).");

                return;
            }

            _enregistrementEnCours = true;

            // INVALIDER LES ANCIENS CALCULS

            _numeroCalcul++;

            IsEnabled = false;

            try
            {
                // RECALCULER LE MONTANT AVANT VALIDATION

                decimal total =
                    await ObtenirMontantAsync(
                        chambre,
                        arrivee,
                        depart);

                if (!IsLoaded)
                    return;

                if (total <= 0)
                {
                    MessageBox.Show(
                        "Le montant de la réservation est invalide.");

                    return;
                }

                if (_ancienneReservation == null)
                {
                    var client =
                        (Client)CmbClient.SelectedItem;

                    if (string.IsNullOrWhiteSpace(
                        client.UtilisateurId))
                    {
                        MessageBox.Show(
                            "Ce client ne possède pas de compte utilisateur.");

                        return;
                    }

                    Reservation.ClientId =
                        client.UtilisateurId;
                }

                Reservation.IdChambre =
                    chambre.IdChambre;

                Reservation.DateArrivee =
                    arrivee;

                Reservation.DateDepart =
                    depart;

                Reservation.NombrePersonnes =
                    personnes;

                Reservation.MontantTotal =
                    total;

                int nuits = (depart - arrivee).Days;

                TxtPrix.Text =
                    $"{total / nuits:N2} DH";

                TxtNuits.Text =
                    nuits.ToString();

                TxtTotal.Text =
                    $"{total:N2} DH";

                if (_ancienneReservation == null)
                {
                    Reservation.Reference =
                        "RES-" + Guid.NewGuid()
                        .ToString("N").ToUpperInvariant();

                    Reservation.DateReservation =
                        DateTime.Now;

                    Reservation.Statut =
                        "En attente";

                    Reservation.QrCode = "";
                }

                DialogResult = true;
            }
            catch (Exception ex)
            {
                if (IsLoaded)
                {
                    MessageBox.Show(
                        "Erreur de calcul du montant : " +
                        ex.Message);
                }
            }
            finally
            {
                _enregistrementEnCours = false;

                if (IsLoaded)
                    IsEnabled = true;
            }
        }

        // ==========================================
        // ANNULER
        // ==========================================

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            _numeroCalcul++;

            DialogResult = false;
        }
    }
}