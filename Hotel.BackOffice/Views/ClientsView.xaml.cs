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
    public partial class ClientsView : UserControl
    {
        private readonly ClientRepository _repository = new();

        private readonly Pagination<Client> _pagination;

        private bool _operationEnCours = false;

        private string _recherche = "";

        private string _statut = "Tous les clients";

        public ClientsView()
        {
            InitializeComponent();

            _pagination = new Pagination<Client>(
                GridClients,
                TxtPagination,
                BtnPrecedent,
                BtnSuivant);

            Loaded += async (s, e) =>
                await ExecuterAsync(
                    () => ChargerClients());

            BtnActualiser.Click += async (s, e) =>
            {
                await ExecuterAsync(async () =>
                {
                    TxtRecherche.Clear();

                    CmbStatut.SelectedIndex = 0;

                    _recherche = "";

                    _statut = "Tous les clients";

                    await ChargerClients();
                });
            };

            BtnAjouter.Click += Ajouter_Click;

            BtnModifier.Click += Modifier_Click;

            BtnRechercher.Click += Rechercher_Click;

            BtnActiver.Click += Activer_Click;

            BtnDesactiver.Click += Desactiver_Click;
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

        // AFFICHER LES CLIENTS

        private async Task ChargerClients(
            bool premierePage = true)
        {
            var clients =
                await _repository.GetAllAsync();

            var resultat = clients.Where(c =>
                (
                    (c.NomComplet ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (c.Email ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (c.Telephone ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (c.Ville ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)
                )
                &&
                (
                    _statut == "Tous les clients"

                    || (_statut == "Actifs" && c.EstActif)

                    || (_statut == "Inactifs" && !c.EstActif)
                )
            )
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .ThenBy(c => c.IdClient)
            .ToList();

            _pagination.Charger(
                resultat,
                premierePage);

            TxtNombreClients.Text =
                $"{resultat.Count} client(s) trouvé(s)";
        }

        // AJOUTER UN CLIENT

        private async void Ajouter_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            var formulaire = new ClientForm();

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.AjouterAsync(
                        formulaire.Client);

                    MessageBox.Show(
                        "Client ajouté avec succès.");

                    await ChargerClients(false);
                });
            }
        }

        // MODIFIER UN CLIENT

        private async void Modifier_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridClients.SelectedItem is not Client client)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un client.");

                return;
            }

            var formulaire = new ClientForm(client);

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.ModifierAsync(
                        formulaire.Client);

                    MessageBox.Show(
                        "Client modifié avec succès.");

                    await ChargerClients(false);
                });
            }
        }

        // RECHERCHER ET FILTRER

        private async void Rechercher_Click(
            object sender,
            RoutedEventArgs e)
        {
            await ExecuterAsync(async () =>
            {
                _recherche = TxtRecherche.Text.Trim();

                _statut =
                    (CmbStatut.SelectedItem as ComboBoxItem)
                    ?.Content?.ToString()
                    ?? "Tous les clients";

                await ChargerClients();
            });
        }

        // ACTIVER UN CLIENT

        private async void Activer_Click(
            object sender,
            RoutedEventArgs e)
        {
            await ChangerStatut(true);
        }

        // DESACTIVER UN CLIENT

        private async void Desactiver_Click(
            object sender,
            RoutedEventArgs e)
        {
            await ChangerStatut(false);
        }

        // MODIFIER LE STATUT

        private async Task ChangerStatut(bool estActif)
        {
            if (_operationEnCours)
                return;

            if (GridClients.SelectedItem is not Client client)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un client.");

                return;
            }

            if (client.EstActif == estActif)
            {
                MessageBox.Show(estActif
                    ? "Ce client est déjà actif."
                    : "Ce client est déjà inactif.");

                return;
            }

            string action = estActif
                ? "activer"
                : "désactiver";

            var confirmation = MessageBox.Show(
                $"Voulez-vous {action} ce client ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            await ExecuterAsync(async () =>
            {
                await _repository.ChangerStatutAsync(
                    client.IdClient,
                    estActif);

                MessageBox.Show(estActif
                    ? "Client activé avec succès."
                    : "Client désactivé avec succès.");

                await ChargerClients(false);
            });
        }
    }
}