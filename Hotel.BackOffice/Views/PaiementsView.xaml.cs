using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Services;
using System.IO;
using Microsoft.Win32;

namespace Hotel.BackOffice.Views
{
    public partial class PaiementsView : UserControl
    {
        private readonly PaiementRepository
            _paiementRepository = new();

        private readonly ReservationRepository
            _reservationRepository = new();

        private readonly Pagination<Paiement> _pagination;

        private List<Paiement> _paiements = new();

        private bool _operationEnCours = false;

        private string _recherche = "";

        private string _mode = "Tous";

        private DateTime? _dateDebut;

        private DateTime? _dateFin;

        public PaiementsView()
        {
            InitializeComponent();

            _pagination = new Pagination<Paiement>(
                GridPaiements,
                TxtPagination,
                BtnPrecedent,
                BtnSuivant);

            Loaded += async (s, e) =>
                await ExecuterAsync(
                    () => ChargerPaiements());

            BtnActualiser.Click += async (s, e) =>
            {
                await ExecuterAsync(async () =>
                {
                    TxtRecherche.Clear();

                    CmbMode.SelectedIndex = 0;

                    DpDebut.SelectedDate = null;

                    DpFin.SelectedDate = null;

                    _recherche = "";

                    _mode = "Tous";

                    _dateDebut = null;

                    _dateFin = null;

                    await ChargerPaiements();
                });
            };

            BtnAjouter.Click += BtnAjouter_Click;

            BtnRechercher.Click += BtnRechercher_Click;

            BtnDetails.Click += BtnDetails_Click;

            BtnRecu.Click += ExporterRecu_Click;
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

        // CHARGER LES PAIEMENTS

        private async Task ChargerPaiements(
            bool premierePage = true)
        {
            _paiements =
                await _paiementRepository.GetAllAsync();

            AppliquerFiltres(premierePage);

            await ChargerStatistiques();
        }

        // FILTRAGE ET PAGINATION

        private void AppliquerFiltres(
            bool premierePage = true)
        {
            var resultat = _paiements.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(_recherche))
            {
                resultat = resultat.Where(p =>

                    (p.Reference ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    (p.ReferenceReservation ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    (p.NomClient ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (_mode != "Tous")
            {
                resultat = resultat.Where(p =>
                    p.ModePaiement == _mode);
            }

            if (_dateDebut.HasValue)
            {
                resultat = resultat.Where(p =>
                    p.DatePaiement.Date >=
                    _dateDebut.Value.Date);
            }

            if (_dateFin.HasValue)
            {
                resultat = resultat.Where(p =>
                    p.DatePaiement.Date <=
                    _dateFin.Value.Date);
            }

            var liste = resultat
                .OrderByDescending(p => p.DatePaiement)
                .ThenByDescending(p => p.IdPaiement)
                .ToList();

            _pagination.Charger(
                liste,
                premierePage);

            TxtResultat.Text =
                $"{liste.Count} paiement(s) trouvé(s)";
        }

        // CALCULER LES STATISTIQUES

        private async Task ChargerStatistiques()
        {
            var reservations =
                await _reservationRepository.GetAllAsync();

            var paiementsValides = _paiements
                .Where(p => p.Statut == "Validé")
                .ToList();

            decimal totalEncaisse = paiementsValides
                .Sum(p => p.Montant);

            decimal resteEncaisser = 0;

            foreach (var reservation in reservations
                .Where(r => r.Statut == "Confirmée"))
            {
                decimal montantPaye = paiementsValides
                    .Where(p =>
                        p.IdReservation ==
                        reservation.IdReservation)
                    .Sum(p => p.Montant);

                resteEncaisser += Math.Max(
                    0,
                    reservation.MontantTotal - montantPaye);
            }

            TxtTotalEncaisse.Text =
                $"{totalEncaisse:N2} DH";

            TxtNombrePaiements.Text =
                paiementsValides.Count.ToString();

            TxtResteEncaisser.Text =
                $"{resteEncaisser:N2} DH";
        }

        // AJOUTER UN PAIEMENT

        private async void BtnAjouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            var formulaire = new PaiementForm();

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _paiementRepository.AjouterAsync(
                        formulaire.Paiement);

                    MessageBox.Show(
                        "Le paiement a été enregistré avec succès.",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    await ChargerPaiements(false);
                });
            }
        }

        // RECHERCHER ET FILTRER

        private async void BtnRechercher_Click(
            object sender, RoutedEventArgs e)
        {
            DateTime? dateDebut =
                DpDebut.SelectedDate;

            DateTime? dateFin =
                DpFin.SelectedDate;

            if (dateDebut.HasValue &&
                dateFin.HasValue &&
                dateDebut.Value.Date > dateFin.Value.Date)
            {
                MessageBox.Show(
                    "La date de début doit être " +
                    "antérieure ou égale à la date de fin.");

                return;
            }

            await ExecuterAsync(async () =>
            {
                _recherche =
                    TxtRecherche.Text.Trim();

                _mode =
                    (CmbMode.SelectedItem as ComboBoxItem)
                    ?.Content?.ToString()
                    ?? "Tous";

                _dateDebut = dateDebut;

                _dateFin = dateFin;

                await ChargerPaiements();
            });
        }

        // AFFICHER LES DETAILS

        private async void BtnDetails_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridPaiements.SelectedItem
                is not Paiement paiement)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un paiement.");

                return;
            }

            await ExecuterAsync(async () =>
            {
                decimal montantPaye =
                    await _paiementRepository
                    .GetMontantPayeAsync(
                        paiement.IdReservation);

                decimal reste = Math.Max(
                    0,
                    paiement.MontantReservation -
                    montantPaye);

                string situation = reste == 0
                    ? "Totalement payé"
                    : montantPaye > 0
                        ? "Partiellement payé"
                        : "Non payé";

                MessageBox.Show(

                    $"Référence : {paiement.Reference}\n\n" +

                    $"Réservation : " +
                    $"{paiement.ReferenceReservation}\n\n" +

                    $"Client : {paiement.NomClient}\n\n" +

                    $"Date : " +
                    $"{paiement.DatePaiement:dd/MM/yyyy HH:mm}\n\n" +

                    $"Mode : {paiement.ModePaiement}\n\n" +

                    $"Montant du paiement : " +
                    $"{paiement.Montant:N2} DH\n\n" +

                    $"Total de la réservation : " +
                    $"{paiement.MontantReservation:N2} DH\n\n" +

                    $"Total déjà payé : " +
                    $"{montantPaye:N2} DH\n\n" +

                    $"Reste à payer : {reste:N2} DH\n\n" +

                    $"Situation : {situation}\n\n" +

                    $"Statut : {paiement.Statut}",

                    "Détails du paiement",

                    MessageBoxButton.OK,

                    MessageBoxImage.Information);
            });
        }

        // EXPORTER LE RECU PDF

        private async void ExporterRecu_Click(
            object sender, RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridPaiements.SelectedItem
                is not Paiement paiement)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un paiement.");

                return;
            }

            if (paiement.Statut != "Validé")
            {
                MessageBox.Show(
                    "Le paiement doit être validé.");

                return;
            }

            var dialogue = new SaveFileDialog
            {
                Filter = "Document PDF (*.pdf)|*.pdf",

                FileName = "Recu_" + paiement.Reference,

                DefaultExt = ".pdf",

                AddExtension = true
            };

            if (dialogue.ShowDialog() != true)
                return;

            await ExecuterAsync(async () =>
            {
                var paiements =
                    await _paiementRepository.GetAllAsync();

                var paiementActuel =
                    paiements.FirstOrDefault(p =>
                        p.IdPaiement == paiement.IdPaiement);

                if (paiementActuel == null ||
                    paiementActuel.Statut != "Validé")
                {
                    MessageBox.Show(
                        "Ce paiement n'est plus valide.");

                    return;
                }

                var service = new PdfService();

                byte[] pdf = await Task.Run(
                    () => service.GenererRecuPaiement(
                        paiementActuel));

                await File.WriteAllBytesAsync(
                    dialogue.FileName, pdf);

                MessageBox.Show(
                    "Reçu de paiement généré avec succès.",
                    "Exportation PDF",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            });
        }
    }
}