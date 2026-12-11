using System;
using System.Windows;
using System.Collections.Generic;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class TarifForm : Window
    {
        public Tarif Tarif { get; private set; }

        public TarifForm(
            List<TypeChambre> types,
            Tarif? tarif = null)
        {
            InitializeComponent();

            Tarif = new Tarif();

            CmbType.ItemsSource = types;
            CmbType.SelectedIndex = 0;

            DpDebut.SelectedDate = DateTime.Today;
            DpFin.SelectedDate = DateTime.Today.AddMonths(1);

            if (tarif != null)
            {
                Tarif.IdTarif = tarif.IdTarif;

                TxtTitre.Text = "Modifier un tarif";

                CmbType.SelectedValue = tarif.IdTypeChambre;

                TxtPrix.Text = tarif.PrixParNuit.ToString();

                DpDebut.SelectedDate = tarif.DateDebut;

                DpFin.SelectedDate = tarif.DateFin;
            }
        }

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (CmbType.SelectedItem is not TypeChambre type)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un type de chambre.");
                return;
            }

            if (!decimal.TryParse(TxtPrix.Text, out decimal prix)
                || prix <= 0)
            {
                MessageBox.Show(
                    "Veuillez saisir un prix valide.");
                return;
            }

            if (!DpDebut.SelectedDate.HasValue ||
                !DpFin.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Veuillez sélectionner les dates.");
                return;
            }

            if (DpFin.SelectedDate.Value <
                DpDebut.SelectedDate.Value)
            {
                MessageBox.Show(
                    "La date de fin doit être supérieure ou égale à la date de début.");
                return;
            }

            Tarif.IdTypeChambre = type.IdTypeChambre;
            Tarif.NomType = type.Nom;
            Tarif.PrixParNuit = prix;
            Tarif.DateDebut = DpDebut.SelectedDate.Value;
            Tarif.DateFin = DpFin.SelectedDate.Value;

            DialogResult = true;
        }

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}