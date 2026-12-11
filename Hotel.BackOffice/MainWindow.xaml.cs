using System;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Hotel.BackOffice.Views;
using Hotel.BackOffice.Data;

namespace Hotel.BackOffice
{
    public partial class MainWindow : Window
    {
        private readonly DashboardRepository
            _dashboardRepository = new();

        private readonly ReservationRepository
            _reservationRepository = new();

        private readonly DispatcherTimer _timer = new();

        private bool _actualisationEnCours = false;

        private bool _fenetreFermee = false;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += InitialiserAsync;

            _timer.Interval = TimeSpan.FromSeconds(30);

            _timer.Tick += async (s, e) =>
            {
                if (DashboardPanel.Visibility ==
                    Visibility.Visible)
                {
                    await ChargerDashboardAsync();
                }
            };

            Closed += (s, e) =>
            {
                _fenetreFermee = true;

                _timer.Stop();
            };
        }

        // INITIALISATION

        private async void InitialiserAsync(
            object sender, RoutedEventArgs e)
        {
            if (App.UtilisateurConnecte == null ||
                App.UtilisateurConnecte.Role != "Administrateur")
            {
                Close();

                return;
            }

            SelectionnerMenu(
                BtnDashboard,
                "Tableau de bord");

            TxtDate.Text = DateTime.Now.ToString(
                "dddd dd MMMM yyyy",
                CultureInfo.GetCultureInfo("fr-FR"));

            try
            {
                await DatabaseTest.TesterConnexionAsync();

                await ChargerDashboardAsync();

                if (!_fenetreFermee && IsLoaded)
                    _timer.Start();
            }
            catch (Exception ex)
            {
                TxtActualisation.Text =
                    "Connexion à la base de données impossible.";

                MessageBox.Show(
                    "Erreur de connexion : " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // CHARGER LES STATISTIQUES

        private async Task ChargerDashboardAsync()
        {
            if (_actualisationEnCours || _fenetreFermee)
                return;

            _actualisationEnCours = true;

            try
            {
                var statistiques =
                    await _dashboardRepository
                        .GetStatistiquesAsync();

                var reservations =
                    await _reservationRepository
                        .GetAllAsync();

                if (_fenetreFermee)
                    return;

                // STATISTIQUES PRINCIPALES

                TxtChambres.Text =
                    statistiques.NombreChambres.ToString();

                TxtReservations.Text =
                    statistiques.NombreReservations.ToString();

                TxtClients.Text =
                    statistiques.NombreClients.ToString();

                TxtRevenus.Text =
                    statistiques.RevenusTotal
                        .ToString("N2") + " DH";

                // STATISTIQUES COMPLEMENTAIRES

                TxtDisponibles.Text =
                    statistiques.ChambresDisponibles.ToString();

                TxtEnAttente.Text =
                    statistiques.ReservationsEnAttente.ToString();

                TxtEmployes.Text =
                    statistiques.NombreEmployes.ToString();

                TxtAlertes.Text =
                    statistiques.AlertesNonLues.ToString();

                // ACTIVITE DU JOUR

                TxtArrivees.Text =
                    statistiques.ArriveesAujourdhui.ToString();

                TxtDeparts.Text =
                    statistiques.DepartsAujourdhui.ToString();

                TxtRevenusMois.Text =
                    statistiques.RevenusMois
                        .ToString("N2") + " DH";

                // OCCUPATION

                TxtOccupation.Text =
                    statistiques.TauxOccupation
                        .ToString("0.##") + " %";

                BarOccupation.Value =
                    Math.Clamp(
                        statistiques.TauxOccupation,
                        0,
                        100);

                TxtOccupees.Text =
                    "Chambres occupées : " +
                    statistiques.ChambresOccupees;

                TxtMaintenance.Text =
                    "En maintenance : " +
                    statistiques.ChambresMaintenance;

                // RESERVATIONS RECENTES

                GridReservations.ItemsSource =
                    reservations
                        .OrderByDescending(
                            r => r.DateReservation)
                        .ThenByDescending(
                            r => r.IdReservation)
                        .Take(5)
                        .ToList();

                // DATE ET ACTUALISATION

                TxtDate.Text = DateTime.Now.ToString(
                    "dddd dd MMMM yyyy",
                    CultureInfo.GetCultureInfo("fr-FR"));

                TxtActualisation.Text =
                    "Dernière actualisation : " +
                    DateTime.Now.ToString("HH:mm:ss") +
                    " — Actualisation automatique toutes les 30 secondes.";

            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Erreur du tableau de bord : " +
                    ex.GetType().Name);

                if (_fenetreFermee)
                    return;

                TxtChambres.Text = "—";
                TxtReservations.Text = "—";
                TxtClients.Text = "—";
                TxtRevenus.Text = "—";

                TxtDisponibles.Text = "—";
                TxtEnAttente.Text = "—";
                TxtEmployes.Text = "—";
                TxtAlertes.Text = "—";

                TxtArrivees.Text = "—";
                TxtDeparts.Text = "—";
                TxtRevenusMois.Text = "—";

                TxtOccupation.Text = "—";

                TxtOccupees.Text =
                    "Chambres occupées : —";

                TxtMaintenance.Text =
                    "En maintenance : —";

                BarOccupation.Value = 0;

                GridReservations.ItemsSource = null;

                TxtActualisation.Text =
                    "Impossible d'actualiser les statistiques.";
            }
            finally
            {
                _actualisationEnCours = false;
            }
        }

        // SELECTION DU MENU

        private void SelectionnerMenu(
            object sender,
            string titre)
        {
            foreach (var bouton in
                MenuPanel.Children.OfType<Button>())
            {
                bouton.Tag = null;
            }

            if (sender is Button boutonSelectionne)
            {
                boutonSelectionne.Tag = "Selected";
            }

            TxtTitrePage.Text = titre;
        }

        // AFFICHER UNE PAGE

        private void AfficherPage(
            object page,
            object sender,
            string titre)
        {
            SelectionnerMenu(sender, titre);

            DashboardPanel.Visibility =
                Visibility.Collapsed;

            MainContent.Visibility =
                Visibility.Visible;

            MainContent.Content = page;
        }

        // TABLEAU DE BORD

        private async void Dashboard_Click(
            object sender, RoutedEventArgs e)
        {
            SelectionnerMenu(
                sender,
                "Tableau de bord");

            MainContent.Visibility =
                Visibility.Collapsed;

            MainContent.Content = null;

            DashboardPanel.Visibility =
                Visibility.Visible;

            await ChargerDashboardAsync();
        }

        // CHAMBRES

        private void Chambres_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new ChambresView(),
                sender,
                "Gestion des chambres");
        }

        // TYPES ET TARIFS

        private void TypesTarifs_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new TypesTarifsView(),
                sender,
                "Types de chambres et tarifs");
        }

        // DISPONIBILITES

        private void Disponibilites_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new DisponibilitesView(),
                sender,
                "Disponibilités des chambres");
        }

        // CLIENTS

        private void Clients_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new ClientsView(),
                sender,
                "Gestion des clients");
        }

        // EMPLOYES

        private void Employes_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new EmployesView(),
                sender,
                "Gestion des employés");
        }

        // RESERVATIONS

        private void Reservations_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new ReservationsView(),
                sender,
                "Gestion des réservations");
        }

        // PAIEMENTS

        private void Paiements_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new PaiementsView(),
                sender,
                "Gestion des paiements");
        }

        // ALERTES

        private void Alertes_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new AlertesView(),
                sender,
                "Alertes et notifications");
        }

        // IMPORT ET EXPORT

        private void ImportExport_Click(
            object sender, RoutedEventArgs e)
        {
            AfficherPage(
                new ImportExportView(),
                sender,
                "Importation et exportation");
        }

        // DECONNEXION

        private void Deconnexion_Click(
            object sender, RoutedEventArgs e)
        {
            var resultat = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat != MessageBoxResult.Yes)
                return;

            _timer.Stop();

            ((App)Application.Current).Deconnecter();
        }
    }
}