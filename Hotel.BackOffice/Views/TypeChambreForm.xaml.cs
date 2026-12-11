using System.Windows;
using Hotel.BackOffice.Models;

namespace Hotel.BackOffice.Views
{
    public partial class TypeChambreForm : Window
    {
        public TypeChambre TypeChambre { get; private set; }

        public TypeChambreForm(TypeChambre? type = null)
        {
            InitializeComponent();

            TypeChambre = new TypeChambre();

            if (type != null)
            {
                TypeChambre.IdTypeChambre = type.IdTypeChambre;

                TxtTitre.Text = "Modifier un type de chambre";
                TxtNom.Text = type.Nom;
                TxtDescription.Text = type.Description;
                TxtCapacite.Text = type.Capacite.ToString();
            }
        }

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text))
            {
                MessageBox.Show("Veuillez saisir le nom du type.");
                return;
            }

            if (!int.TryParse(TxtCapacite.Text, out int capacite)
                || capacite <= 0)
            {
                MessageBox.Show("Veuillez saisir une capacité valide.");
                return;
            }

            TypeChambre.Nom = TxtNom.Text.Trim();
            TypeChambre.Description = TxtDescription.Text.Trim();
            TypeChambre.Capacite = capacite;

            DialogResult = true;
        }

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}