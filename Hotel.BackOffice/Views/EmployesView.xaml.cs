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
    public partial class EmployesView : UserControl
    {
        private readonly EmployeRepository _repository = new();

        private readonly Pagination<Employe> _pagination;

        private bool _operationEnCours = false;

        private string _recherche = "";

        private string _poste = "Tous les postes";

        private string _statut = "Tous";

        public EmployesView()
        {
            InitializeComponent();

            _pagination = new Pagination<Employe>(
                GridEmployes,
                TxtPagination,
                BtnPrecedent,
                BtnSuivant);

            Loaded += async (s, e) =>
                await ExecuterAsync(
                    () => ChargerEmployes());

            BtnActualiser.Click += async (s, e) =>
            {
                await ExecuterAsync(async () =>
                {
                    TxtRecherche.Clear();

                    CmbPoste.SelectedIndex = 0;

                    CmbStatut.SelectedIndex = 0;

                    _recherche = "";

                    _poste = "Tous les postes";

                    _statut = "Tous";

                    await ChargerEmployes();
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

        // AFFICHER LES EMPLOYES

        private async Task ChargerEmployes(
            bool premierePage = true)
        {
            var employes =
                await _repository.GetAllAsync();

            var resultat = employes.Where(emp =>
                (
                    (emp.NomComplet ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (emp.Email ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (emp.Telephone ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || (emp.Poste ?? "").Contains(
                        _recherche,
                        StringComparison.OrdinalIgnoreCase)
                )
                &&
                (
                    _poste == "Tous les postes"

                    || emp.Poste == _poste
                )
                &&
                (
                    _statut == "Tous"

                    || (_statut == "Actifs" && emp.EstActif)

                    || (_statut == "Inactifs" && !emp.EstActif)
                )
            )
            .OrderBy(emp => emp.Nom)
            .ThenBy(emp => emp.Prenom)
            .ThenBy(emp => emp.IdEmploye)
            .ToList();

            _pagination.Charger(
                resultat,
                premierePage);

            TxtNombreEmployes.Text =
                $"{resultat.Count} employé(s) trouvé(s)";
        }

        // AJOUTER UN EMPLOYE

        private async void Ajouter_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            var formulaire = new EmployeForm();

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.AjouterAsync(
                        formulaire.Employe);

                    MessageBox.Show(
                        "Employé ajouté avec succès.");

                    await ChargerEmployes(false);
                });
            }
        }

        // MODIFIER UN EMPLOYE

        private async void Modifier_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridEmployes.SelectedItem is not Employe employe)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un employé.");

                return;
            }

            var formulaire = new EmployeForm(employe);

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterAsync(async () =>
                {
                    await _repository.ModifierAsync(
                        formulaire.Employe);

                    MessageBox.Show(
                        "Employé modifié avec succès.");

                    await ChargerEmployes(false);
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

                _poste =
                    (CmbPoste.SelectedItem as ComboBoxItem)
                    ?.Content?.ToString()
                    ?? "Tous les postes";

                _statut =
                    (CmbStatut.SelectedItem as ComboBoxItem)
                    ?.Content?.ToString()
                    ?? "Tous";

                await ChargerEmployes();
            });
        }

        // ACTIVER UN EMPLOYE

        private async void Activer_Click(
            object sender,
            RoutedEventArgs e)
        {
            await ChangerStatut(true);
        }

        // DESACTIVER UN EMPLOYE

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

            if (GridEmployes.SelectedItem is not Employe employe)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un employé.");

                return;
            }

            if (employe.EstActif == estActif)
            {
                MessageBox.Show(estActif
                    ? "Cet employé est déjà actif."
                    : "Cet employé est déjà inactif.");

                return;
            }

            string action = estActif
                ? "activer"
                : "désactiver";

            var confirmation = MessageBox.Show(
                $"Voulez-vous {action} cet employé ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            await ExecuterAsync(async () =>
            {
                await _repository.ChangerStatutAsync(
                    employe.IdEmploye,
                    estActif);

                MessageBox.Show(estActif
                    ? "Employé activé avec succès."
                    : "Employé désactivé avec succès.");

                await ChargerEmployes(false);
            });
        }
    }
}