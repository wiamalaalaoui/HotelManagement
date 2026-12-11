using System.Net.Mail;
using System.Windows;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class ClientForm : Window
    {
        public Client Client { get; private set; }

        public ClientForm(Client? client = null)
        {
            InitializeComponent();

            Client = new Client();

            if (client != null)
            {
                Client = new Client
                {
                    IdClient = client.IdClient,
                    UtilisateurId = client.UtilisateurId,
                    Nom = client.Nom,
                    Prenom = client.Prenom,
                    Email = client.Email,
                    Telephone = client.Telephone,
                    Adresse = client.Adresse,
                    Ville = client.Ville,
                    Pays = client.Pays,
                    DateInscription = client.DateInscription,
                    EstActif = client.EstActif
                };

                TxtTitre.Text = "Modifier un client";

                TxtNom.Text = Client.Nom;

                TxtPrenom.Text = Client.Prenom;

                TxtEmail.Text = Client.Email;

                TxtTelephone.Text = Client.Telephone;

                TxtAdresse.Text = Client.Adresse;

                TxtVille.Text = Client.Ville;

                TxtPays.Text = Client.Pays;

                ChkActif.IsChecked = Client.EstActif;
            }
        }

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le nom du client.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPrenom.Text))
            {
                MessageBox.Show(
                    "Veuillez saisir le prénom du client.");
                return;
            }

            if (!MailAddress.TryCreate(
                TxtEmail.Text.Trim(), out _))
            {
                MessageBox.Show(
                    "Veuillez saisir une adresse email valide.");
                return;
            }

            Client.Nom = TxtNom.Text.Trim();

            Client.Prenom = TxtPrenom.Text.Trim();

            Client.Email = TxtEmail.Text.Trim();

            Client.Telephone = TxtTelephone.Text.Trim();

            Client.Adresse = TxtAdresse.Text.Trim();

            Client.Ville = TxtVille.Text.Trim();

            Client.Pays = TxtPays.Text.Trim();

            Client.EstActif = ChkActif.IsChecked == true;

            DialogResult = true;
        }

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}