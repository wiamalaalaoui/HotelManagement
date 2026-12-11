using System;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class EmployeForm : Window
    {
        public Employe Employe { get; private set; }

        public EmployeForm(Employe? employe = null)
        {
            InitializeComponent();

            Employe = new Employe();

            DpDateEmbauche.SelectedDate = DateTime.Today;

            if (employe != null)
            {
                Employe = new Employe
                {
                    IdEmploye = employe.IdEmploye,
                    UtilisateurId = employe.UtilisateurId,
                    Nom = employe.Nom,
                    Prenom = employe.Prenom,
                    Email = employe.Email,
                    Telephone = employe.Telephone,
                    Poste = employe.Poste,
                    DateEmbauche = employe.DateEmbauche,
                    EstActif = employe.EstActif
                };

                TxtTitre.Text = "Modifier un employé";

                TxtNom.Text = Employe.Nom;

                TxtPrenom.Text = Employe.Prenom;

                TxtEmail.Text = Employe.Email;

                TxtTelephone.Text = Employe.Telephone;

                DpDateEmbauche.SelectedDate =
                    Employe.DateEmbauche;

                ChkActif.IsChecked = Employe.EstActif;

                foreach (ComboBoxItem item in CmbPoste.Items)
                {
                    if (item.Content.ToString() == Employe.Poste)
                    {
                        CmbPoste.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // ENREGISTRER

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le nom.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPrenom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le prénom.");
                return;
            }

            if (!MailAddress.TryCreate(
                TxtEmail.Text.Trim(), out _))
            {
                MessageBox.Show(
                    "Veuillez saisir une adresse email valide.");
                return;
            }

            if (CmbPoste.SelectedItem is not ComboBoxItem poste)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un poste.");
                return;
            }

            if (!DpDateEmbauche.SelectedDate.HasValue)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une date d'embauche.");
                return;
            }

            Employe.Nom = TxtNom.Text.Trim();

            Employe.Prenom = TxtPrenom.Text.Trim();

            Employe.Email = TxtEmail.Text.Trim();

            Employe.Telephone = TxtTelephone.Text.Trim();

            Employe.Poste = poste.Content.ToString() ?? "";

            Employe.DateEmbauche =
                DpDateEmbauche.SelectedDate.Value;

            Employe.EstActif = ChkActif.IsChecked == true;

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