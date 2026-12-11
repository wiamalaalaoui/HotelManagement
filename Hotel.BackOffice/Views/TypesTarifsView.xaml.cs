using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class TypesTarifsView : UserControl
    {
        private readonly TypeChambreRepository _typeRepository = new();

        private readonly TarifRepository _tarifRepository = new();

        public TypesTarifsView()
        {
            InitializeComponent();

            Loaded += async (s, e) => await ChargerDonnees();

            BtnAjouterType.Click += AjouterType_Click;
            BtnModifierType.Click += ModifierType_Click;
            BtnSupprimerType.Click += SupprimerType_Click;

            BtnActualiserTypes.Click += async (s, e) =>
                await ChargerDonnees();

            BtnAjouterTarif.Click += AjouterTarif_Click;
            BtnModifierTarif.Click += ModifierTarif_Click;
            BtnSupprimerTarif.Click += SupprimerTarif_Click;

            BtnActualiserTarifs.Click += async (s, e) =>
                await ChargerDonnees();
        }

        private async Task ChargerDonnees()
        {
            try
            {
                GridTypes.ItemsSource =
                    await _typeRepository.GetAllAsync();

                GridTarifs.ItemsSource =
                    await _tarifRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // AJOUTER UN TYPE DE CHAMBRE

        private async void AjouterType_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var formulaire = new TypeChambreForm();

                formulaire.Owner = Window.GetWindow(this);

                if (formulaire.ShowDialog() == true)
                {
                    await _typeRepository.AjouterAsync(
                        formulaire.TypeChambre);

                    MessageBox.Show(
                        "Type de chambre ajouté avec succès.");

                    await ChargerDonnees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // MODIFIER UN TYPE DE CHAMBRE

        private async void ModifierType_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridTypes.SelectedItem is not TypeChambre type)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un type de chambre.");
                return;
            }

            try
            {
                var formulaire = new TypeChambreForm(type);

                formulaire.Owner = Window.GetWindow(this);

                if (formulaire.ShowDialog() == true)
                {
                    await _typeRepository.ModifierAsync(
                        formulaire.TypeChambre);

                    MessageBox.Show(
                        "Type de chambre modifié avec succès.");

                    await ChargerDonnees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // SUPPRIMER UN TYPE DE CHAMBRE

        private async void SupprimerType_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridTypes.SelectedItem is not TypeChambre type)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un type de chambre.");
                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous supprimer ce type de chambre ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;

            try
            {
                await _typeRepository.SupprimerAsync(
                    type.IdTypeChambre);

                MessageBox.Show(
                    "Type de chambre supprimé avec succès.");

                await ChargerDonnees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // AJOUTER UN TARIF

        private async void AjouterTarif_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                var types = await _typeRepository.GetAllAsync();

                if (types.Count == 0)
                {
                    MessageBox.Show(
                        "Veuillez d'abord ajouter un type de chambre.");
                    return;
                }

                var formulaire = new TarifForm(types);

                formulaire.Owner = Window.GetWindow(this);

                if (formulaire.ShowDialog() == true)
                {
                    await _tarifRepository.AjouterAsync(
                        formulaire.Tarif);

                    MessageBox.Show(
                        "Tarif ajouté avec succès.");

                    await ChargerDonnees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // MODIFIER UN TARIF

        private async void ModifierTarif_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridTarifs.SelectedItem is not Tarif tarif)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un tarif.");
                return;
            }

            try
            {
                var types = await _typeRepository.GetAllAsync();

                var formulaire = new TarifForm(types, tarif);

                formulaire.Owner = Window.GetWindow(this);

                if (formulaire.ShowDialog() == true)
                {
                    await _tarifRepository.ModifierAsync(
                        formulaire.Tarif);

                    MessageBox.Show(
                        "Tarif modifié avec succès.");

                    await ChargerDonnees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        // SUPPRIMER UN TARIF

        private async void SupprimerTarif_Click(
            object sender, RoutedEventArgs e)
        {
            if (GridTarifs.SelectedItem is not Tarif tarif)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un tarif.");
                return;
            }

            var confirmation = MessageBox.Show(
                "Voulez-vous supprimer ce tarif ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;

            try
            {
                await _tarifRepository.SupprimerAsync(
                    tarif.IdTarif);

                MessageBox.Show(
                    "Tarif supprimé avec succès.");

                await ChargerDonnees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}