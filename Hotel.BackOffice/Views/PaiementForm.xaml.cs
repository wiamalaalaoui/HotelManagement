using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class PaiementForm : Window
    {
        private readonly ReservationRepository
            _reservationRepository = new();

        private readonly PaiementRepository
            _paiementRepository = new();

        private decimal _resteAPayer = 0;

        private int _versionSelection = 0;

        public Paiement Paiement { get; private set; } = new();

        public PaiementForm()
        {
            InitializeComponent();

            Loaded += ChargerReservations;

            CmbReservation.SelectionChanged +=
                Reservation_SelectionChanged;
        }

        // CHARGER LES RÉSERVATIONS CONFIRMÉES

        private async void ChargerReservations(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var reservations =
                    await _reservationRepository.GetAllAsync();

                var paiements =
                    await _paiementRepository.GetAllAsync();

                var reservationsDisponibles = reservations
                    .Where(r =>
                        r.Statut == "Confirmée"
                        &&
                        r.MontantTotal > paiements
                            .Where(p =>
                                p.IdReservation == r.IdReservation
                                &&
                                p.Statut == "Validé")
                            .Sum(p => p.Montant))
                    .ToList();

                CmbReservation.ItemsSource =
                    reservationsDisponibles;

                if (reservationsDisponibles.Count == 0)
                {
                    MessageBox.Show(
                        "Aucune réservation confirmée " +
                        "avec un reste à payer.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement : " + ex.Message);
            }
        }

        // AFFICHER LA SITUATION DU PAIEMENT

        private async void Reservation_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            int version = ++_versionSelection;

            BtnEnregistrer.IsEnabled = false;

            _resteAPayer = 0;

            TxtMontantTotal.Text = "0,00 DH";
            TxtMontantPaye.Text = "0,00 DH";
            TxtReste.Text = "0,00 DH";
            TxtMontant.Text = "";
            TxtReference.Text = "";

            if (CmbReservation.SelectedItem
                is not Reservation reservation)
            {
                return;
            }

            try
            {
                decimal montantPaye =
                    await _paiementRepository
                    .GetMontantPayeAsync(
                        reservation.IdReservation);

                if (version != _versionSelection)
                    return;

                _resteAPayer = Math.Max(
                    0,
                    reservation.MontantTotal - montantPaye);

                TxtReference.Text =
                    "Référence : " + reservation.Reference;

                TxtMontantTotal.Text =
                    $"{reservation.MontantTotal:N2} DH";

                TxtMontantPaye.Text =
                    $"{montantPaye:N2} DH";

                TxtReste.Text =
                    $"{_resteAPayer:N2} DH";

                TxtMontant.Text =
                    _resteAPayer.ToString(
                        "0.00",
                        CultureInfo.CurrentCulture);

                BtnEnregistrer.IsEnabled =
                    _resteAPayer > 0;
            }
            catch (Exception ex)
            {
                if (version == _versionSelection)
                {
                    MessageBox.Show(
                        "Erreur : " + ex.Message);
                }
            }
        }

        // VALIDER LE PAIEMENT

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (CmbReservation.SelectedItem
                is not Reservation reservation)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une réservation.");

                return;
            }

            string texteMontant =
                TxtMontant.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(
                    texteMontant,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal montant)
                || montant <= 0
                || decimal.Round(montant, 2) != montant)
            {
                MessageBox.Show(
                    "Veuillez saisir un montant valide " +
                    "avec deux décimales au maximum.");

                return;
            }

            if (montant > _resteAPayer)
            {
                MessageBox.Show(
                    $"Le montant ne doit pas dépasser " +
                    $"{_resteAPayer:N2} DH.");

                return;
            }

            string mode =
                (CmbMode.SelectedItem as ComboBoxItem)
                ?.Content.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(mode))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un mode de paiement.");

                return;
            }

            var confirmation = MessageBox.Show(
                $"Confirmer l'enregistrement du paiement " +
                $"de {montant:N2} DH par {mode} ?",
                "Confirmation du paiement",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            Paiement = new Paiement
            {
                IdReservation = reservation.IdReservation,

                Montant = montant,

                ModePaiement = mode,

                DatePaiement = DateTime.Now,

                Statut = "Validé"
            };

            DialogResult = true;
        }

        // ANNULER

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}