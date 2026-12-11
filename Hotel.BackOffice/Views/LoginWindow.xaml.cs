using System;
using System.Windows;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthRepository
            _authRepository = new();

        public Utilisateur? UtilisateurConnecte
        {
            get;
            private set;
        }

        public LoginWindow()
        {
            InitializeComponent();

            TxtEmail.Focus();
        }

        private async void Connexion_Click(
            object sender, RoutedEventArgs e)
        {
            TxtErreur.Text = "";

            string email = TxtEmail.Text.Trim();

            string motDePasse = TxtMotDePasse.Password;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                TxtErreur.Text =
                    "Veuillez remplir tous les champs.";

                return;
            }

            BtnConnexion.IsEnabled = false;

            BtnConnexion.Content = "Connexion en cours...";

            try
            {
                var utilisateur =
                    await _authRepository.ConnecterAsync(
                        email,
                        motDePasse);

                if (utilisateur == null)
                {
                    TxtErreur.Text =
                        "Identifiants incorrects ou accès non autorisé.";

                    TxtMotDePasse.Clear();

                    return;
                }

                UtilisateurConnecte = utilisateur;

                TxtMotDePasse.Clear();

                DialogResult = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(
                    "Erreur de connexion : " +
                    ex.GetType().Name);

                TxtErreur.Text =
                    "Connexion impossible. Veuillez réessayer.";
            }
            finally
            {
                BtnConnexion.IsEnabled = true;

                BtnConnexion.Content = "Se connecter";
            }
        }

        private void Quitter_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}