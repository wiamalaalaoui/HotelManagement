using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class AlertesView : UserControl
    {
        private readonly AlerteRepository
            _repository = new();

        private List<Alerte> _alertes = new();

        public AlertesView()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
                await ChargerAlertes();

            BtnActualiser.Click += async (s, e) =>
                await ChargerAlertes();

            BtnRechercher.Click += BtnRechercher_Click;

            BtnDetails.Click += BtnDetails_Click;

            BtnLire.Click += async (s, e) =>
                await ChangerStatut(true);

            BtnNonLue.Click += async (s, e) =>
                await ChangerStatut(false);

            BtnToutLire.Click += BtnToutLire_Click;

            BtnSupprimer.Click += BtnSupprimer_Click;
        }

        // CHARGER LES ALERTES

        private async Task ChargerAlertes()
        {
            try
            {
                _alertes = await _repository.GetAllAsync();

                TxtTotalAlertes.Text =
                    _alertes.Count.ToString();

                TxtNonLues.Text =
                    _alertes.Count(a => !a.EstLue)
                    .ToString();

                TxtLues.Text =
                    _alertes.Count(a => a.EstLue)
                    .ToString();

                AppliquerFiltres();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement : " + ex.Message);
            }
        }

        // RECHERCHE ET FILTRAGE

        private void BtnRechercher_Click(
            object sender, RoutedEventArgs e)
        {
            AppliquerFiltres();
        }

        private void AppliquerFiltres()
        {
            string recherche =
                TxtRecherche.Text.Trim();

            string type =
                (CmbType.SelectedItem as ComboBoxItem)
                ?.Content.ToString() ?? "Tous";

            string statut =
                (CmbStatut.SelectedItem as ComboBoxItem)
                ?.Content.ToString() ?? "Toutes";

            var resultat = _alertes.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                resultat = resultat.Where(a =>

                    a.Titre.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    a.Message.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    a.ReferenceReservation.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (type != "Tous")
            {
                resultat = resultat.Where(a =>
                    a.Type == type);
            }

            if (statut == "Lues")
            {
                resultat = resultat.Where(a =>
                    a.EstLue);
            }
            else if (statut == "Non lues")
            {
                resultat = resultat.Where(a =>
                    !a.EstLue);
            }

            var liste = resultat.ToList();

            GridAlertes.ItemsSource = liste;

            TxtResultat.Text =
                $"{liste.Count} notification(s)";
        }

        // AFFICHER LES DÉTAILS

        private async void BtnDetails_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridAlertes.SelectedItem
                is not Alerte alerte)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une alerte.");

                return;
            }

            try
            {
                MessageBox.Show(

                    $"Titre : {alerte.Titre}\n\n" +

                    $"Message : {alerte.Message}\n\n" +

                    $"Type : {alerte.Type}\n\n" +

                    $"Date : " +
                    $"{alerte.DateCreation:dd/MM/yyyy HH:mm}\n\n" +

                    $"Réservation : " +
                    $"{alerte.ReferenceReservation}\n\n" +

                    $"Statut : {alerte.StatutLecture}",

                    "Détails de la notification",

                    MessageBoxButton.OK,

                    MessageBoxImage.Information);

                if (!alerte.EstLue)
                {
                    await _repository.ChangerStatutAsync(
                        alerte.IdAlerte, true);

                    await ChargerAlertes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
        }

        // MODIFIER LE STATUT

        private async Task ChangerStatut(bool estLue)
        {
            if (GridAlertes.SelectedItem
                is not Alerte alerte)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une alerte.");

                return;
            }

            try
            {
                await _repository.ChangerStatutAsync(
                    alerte.IdAlerte, estLue);

                await ChargerAlertes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
        }

        // TOUT MARQUER COMME LU

        private async void BtnToutLire_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                await _repository.ToutMarquerCommeLuAsync();

                await ChargerAlertes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
        }

        // SUPPRIMER UNE ALERTE

        private async void BtnSupprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridAlertes.SelectedItem
                is not Alerte alerte)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une alerte.");

                return;
            }

            var confirmation = MessageBox.Show(

                "Voulez-vous supprimer cette notification ?",

                "Confirmation",

                MessageBoxButton.YesNo,

                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            try
            {
                await _repository.SupprimerAsync(
                    alerte.IdAlerte);

                await ChargerAlertes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
        }
    }
}