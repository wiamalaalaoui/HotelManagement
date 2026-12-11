using System;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Data;

namespace Hotel.BackOffice.Views
{
    public partial class DisponibilitesView : UserControl
    {
        private readonly DisponibiliteRepository _repository = new();

        public DisponibilitesView()
        {
            InitializeComponent();

            DpArrivee.SelectedDate = DateTime.Today;

            DpDepart.SelectedDate =
                DateTime.Today.AddDays(1);

            DpArrivee.DisplayDateStart = DateTime.Today;

            DpDepart.DisplayDateStart =
                DateTime.Today.AddDays(1);
        }

        private async void Rechercher_Click(
            object sender, RoutedEventArgs e)
        {
            GridDisponibilites.ItemsSource = null;
            TxtResultat.Text = "";

            if (DpArrivee.SelectedDate == null
                || DpDepart.SelectedDate == null)
            {
                MessageBox.Show(
                    "Veuillez sélectionner les deux dates.");
                return;
            }

            DateTime arrivee = DpArrivee.SelectedDate.Value;
            DateTime depart = DpDepart.SelectedDate.Value;

            if (arrivee.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "La date d'arrivée ne peut pas être passée.");
                return;
            }

            if (depart.Date <= arrivee.Date)
            {
                MessageBox.Show(
                    "La date de départ doit être après la date d'arrivée.");
                return;
            }

            if (!int.TryParse(
                TxtPersonnes.Text, out int personnes)
                || personnes <= 0)
            {
                MessageBox.Show(
                    "Veuillez saisir un nombre de personnes valide.");
                return;
            }

            var bouton = sender as Button;

            if (bouton != null)
                bouton.IsEnabled = false;

            try
            {
                TxtResultat.Text = "Recherche en cours...";

                var chambres = await _repository.RechercherAsync(
                    arrivee,
                    depart,
                    personnes);

                GridDisponibilites.ItemsSource = chambres;

                int nuits = (depart.Date - arrivee.Date).Days;

                TxtResultat.Text =
                    $"{chambres.Count} chambre(s) disponible(s) " +
                    $"pour {nuits} nuit(s).";
            }
            catch (Exception ex)
            {
                TxtResultat.Text = "La recherche a échoué.";

                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
            finally
            {
                if (bouton != null)
                    bouton.IsEnabled = true;
            }
        }
    }
}