using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using System.ComponentModel;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class ChambresView : UserControl
    {
        private readonly ChambreRepository _repository = new();

        private readonly TypeChambreRepository _typeRepository = new();

        private List<Chambre> _toutesChambres = new();

        private List<Chambre> _chambresFiltrees = new();

        private const int TaillePage = 10;

        private int _pageActuelle = 1;

        private int _nombrePages = 1;

        private string _recherche = "";

        private TypeChambre? _typeSelectionne;

        private string _colonneTri = nameof(Chambre.Numero);

        private ListSortDirection _directionTri =
            ListSortDirection.Ascending;

        private bool _operationEnCours = false;

        public ChambresView()
        {
            InitializeComponent();

            Loaded += async (s, e) =>
            {
                await ExecuterOperationAsync(async () =>
                {
                    await ChargerTypes();

                    await ChargerChambres();
                });
            };

            BtnActualiser.Click += async (s, e) =>
            {
                await ExecuterOperationAsync(async () =>
                {
                    TxtRecherche.Clear();

                    _recherche = "";

                    _typeSelectionne = null;

                    _pageActuelle = 1;

                    await ChargerTypes();

                    await ChargerChambres();
                });
            };

            BtnAjouter.Click += Ajouter_Click;

            BtnModifier.Click += Modifier_Click;

            BtnSupprimer.Click += Supprimer_Click;

            BtnRechercher.Click += Rechercher_Click;

            BtnPrecedent.Click += Precedent_Click;

            BtnSuivant.Click += Suivant_Click;

            GridChambres.Sorting += GridChambres_Sorting;
        }

        // GESTION DES OPERATIONS

        private async Task ExecuterOperationAsync(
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

        // CHARGEMENT DES TYPES DE CHAMBRES

        private async Task ChargerTypes()
        {
            var types =
                await _typeRepository.GetAllAsync();

            types.Insert(0, new TypeChambre
            {
                IdTypeChambre = 0,
                Nom = "Tous les types"
            });

            CmbType.ItemsSource = types;

            CmbType.SelectedIndex = 0;
        }

        // CHARGEMENT DES CHAMBRES

        private async Task ChargerChambres()
        {
            _toutesChambres =
                (await _repository.GetAllAsync()).ToList();

            AppliquerFiltres();
        }

        // RECHERCHE ET FILTRAGE

        private void AppliquerFiltres()
        {
            _chambresFiltrees = _toutesChambres
                .Where(c =>
                    (
                        (c.Numero ?? "").Contains(
                            _recherche,
                            StringComparison.OrdinalIgnoreCase)

                        || (c.TypeChambre ?? "").Contains(
                            _recherche,
                            StringComparison.OrdinalIgnoreCase)

                        || (c.Description ?? "").Contains(
                            _recherche,
                            StringComparison.OrdinalIgnoreCase)
                    )
                    &&
                    (
                        _typeSelectionne == null

                        || _typeSelectionne.IdTypeChambre == 0

                        || c.IdTypeChambre ==
                           _typeSelectionne.IdTypeChambre

                        || (c.IdTypeChambre == null
                            && c.TypeChambre ==
                               _typeSelectionne.Nom)
                    )
                )
                .ToList();

            AppliquerTri();

            AfficherPage();
        }

        // TRI DE TOUS LES RESULTATS

        private void AppliquerTri()
        {
            Func<Chambre, object> cle = _colonneTri switch
            {
                nameof(Chambre.TypeChambre) =>
                    c => c.TypeChambre ?? "",

                nameof(Chambre.Etage) =>
                    c => c.Etage,

                nameof(Chambre.Capacite) =>
                    c => c.Capacite,

                nameof(Chambre.PrixParNuit) =>
                    c => c.PrixParNuit,

                nameof(Chambre.Statut) =>
                    c => c.Statut ?? "",

                _ => c => c.Numero ?? ""
            };

            if (_directionTri ==
                ListSortDirection.Ascending)
            {
                _chambresFiltrees = _chambresFiltrees
                    .OrderBy(cle)
                    .ThenBy(c => c.IdChambre)
                    .ToList();
            }
            else
            {
                _chambresFiltrees = _chambresFiltrees
                    .OrderByDescending(cle)
                    .ThenBy(c => c.IdChambre)
                    .ToList();
            }
        }

        // EVENEMENT DE TRI DU TABLEAU

        private void GridChambres_Sorting(
            object sender,
            DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string colonne =
                e.Column.SortMemberPath;

            if (string.IsNullOrWhiteSpace(colonne))
                return;

            if (_colonneTri == colonne)
            {
                _directionTri =
                    _directionTri ==
                    ListSortDirection.Ascending

                    ? ListSortDirection.Descending

                    : ListSortDirection.Ascending;
            }
            else
            {
                _colonneTri = colonne;

                _directionTri =
                    ListSortDirection.Ascending;
            }

            _pageActuelle = 1;

            AppliquerTri();

            AfficherPage();
        }

        // AFFICHAGE DE LA PAGE ACTUELLE

        private void AfficherPage()
        {
            int total = _chambresFiltrees.Count;

            _nombrePages = Math.Max(
                1,
                (int)Math.Ceiling(
                    total / (double)TaillePage));

            _pageActuelle = Math.Clamp(
                _pageActuelle,
                1,
                _nombrePages);

            var chambresPage = _chambresFiltrees
                .Skip((_pageActuelle - 1) * TaillePage)
                .Take(TaillePage)
                .ToList();

            GridChambres.ItemsSource = chambresPage;

            GridChambres.SelectedItem = null;

            foreach (var colonne in GridChambres.Columns)
            {
                colonne.SortDirection =
                    colonne.SortMemberPath == _colonneTri
                    ? _directionTri
                    : null;
            }

            TxtNombreChambres.Text =
                $"{total} chambre(s)";

            int debut = total == 0
                ? 0
                : (_pageActuelle - 1) * TaillePage + 1;

            int fin = Math.Min(
                _pageActuelle * TaillePage,
                total);

            TxtPagination.Text =
                $"Page {_pageActuelle} sur {_nombrePages}" +
                $" — {debut} à {fin} sur {total}";

            BtnPrecedent.IsEnabled =
                _pageActuelle > 1;

            BtnSuivant.IsEnabled =
                _pageActuelle < _nombrePages;
        }

        // PAGE PRECEDENTE

        private void Precedent_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_pageActuelle > 1)
            {
                _pageActuelle--;

                AfficherPage();
            }
        }

        // PAGE SUIVANTE

        private void Suivant_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_pageActuelle < _nombrePages)
            {
                _pageActuelle++;

                AfficherPage();
            }
        }

        // AJOUTER UNE CHAMBRE

        private async void Ajouter_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            var formulaire = new ChambreForm();

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterOperationAsync(async () =>
                {
                    await _repository.AjouterAsync(
                        formulaire.Chambre);

                    MessageBox.Show(
                        "Chambre ajoutée avec succès.");

                    await ChargerChambres();
                });
            }
        }

        // MODIFIER UNE CHAMBRE

        private async void Modifier_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridChambres.SelectedItem is not Chambre chambre)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une chambre.");

                return;
            }

            var formulaire = new ChambreForm(chambre);

            formulaire.Owner = Window.GetWindow(this);

            if (formulaire.ShowDialog() == true)
            {
                await ExecuterOperationAsync(async () =>
                {
                    await _repository.ModifierAsync(
                        formulaire.Chambre);

                    MessageBox.Show(
                        "Chambre modifiée avec succès.");

                    await ChargerChambres();
                });
            }
        }

        // SUPPRIMER UNE CHAMBRE

        private async void Supprimer_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_operationEnCours)
                return;

            if (GridChambres.SelectedItem is not Chambre chambre)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une chambre.");

                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous supprimer cette chambre ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;

            await ExecuterOperationAsync(async () =>
            {
                await _repository.SupprimerAsync(
                    chambre.IdChambre);

                MessageBox.Show(
                    "Chambre supprimée avec succès.");

                await ChargerChambres();
            });
        }

        // RECHERCHER UNE CHAMBRE

        private async void Rechercher_Click(
            object sender,
            RoutedEventArgs e)
        {
            await ExecuterOperationAsync(async () =>
            {
                _recherche = TxtRecherche.Text.Trim();

                _typeSelectionne =
                    CmbType.SelectedItem as TypeChambre;

                _pageActuelle = 1;

                await ChargerChambres();
            });
        }
    }
}