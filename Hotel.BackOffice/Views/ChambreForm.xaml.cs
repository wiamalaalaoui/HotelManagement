using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Data;

namespace Hotel.BackOffice.Views
{
    public partial class ChambreForm : Window
    {
        private readonly TypeChambreRepository
            _typeRepository = new();

        private readonly TarifRepository
            _tarifRepository = new();

        private readonly Chambre? _chambreExistante;

        private string? _imageSelectionnee;

        private bool _imageSupprimee = false;

        private bool _chargement = true;

        private bool _enregistrementEnCours = false;

        private int _numeroRechercheTarif = 0;

        private const long TailleMaxImage =
            5 * 1024 * 1024;

        public Chambre Chambre { get; private set; }

        public ChambreForm(Chambre? chambre = null)
        {
            InitializeComponent();

            _chambreExistante = chambre;

            Chambre = new Chambre
            {
                IdChambre = chambre?.IdChambre ?? 0
            };

            Loaded += ChambreForm_Loaded;
        }

        // CHARGEMENT DU FORMULAIRE

        private async void ChambreForm_Loaded(
            object sender, RoutedEventArgs e)
        {
            BtnEnregistrer.IsEnabled = false;

            try
            {
                var types =
                    await _typeRepository.GetAllAsync();

                CmbType.ItemsSource = types;

                if (_chambreExistante != null)
                {
                    var chambre = _chambreExistante;

                    TxtTitre.Text = "Modifier une chambre";

                    TxtNumero.Text = chambre.Numero;

                    TxtEtage.Text =
                        chambre.Etage.ToString();

                    TxtPrix.Text =
                        chambre.PrixParNuit.ToString();

                    TxtDescription.Text =
                        chambre.Description;

                    TxtImage.Text = chambre.ImageUrl;

                    if (chambre.IdTypeChambre.HasValue)
                    {
                        CmbType.SelectedValue =
                            chambre.IdTypeChambre.Value;
                    }
                    else
                    {
                        CmbType.SelectedItem = types.Find(
                            t => t.Nom == chambre.TypeChambre);
                    }

                    TxtCapacite.Text =
                        chambre.Capacite.ToString();

                    SelectionnerStatut(chambre.Statut);

                    AfficherImageExistante(
                        chambre.ImageUrl);

                    _chargement = false;
                }
                else
                {
                    TxtEtage.Text = "0";

                    SelectionnerStatut("Disponible");

                    _chargement = false;

                    CmbType.SelectedIndex = 0;
                }

                BtnEnregistrer.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de chargement : " + ex.Message);
            }
        }

        // CHANGEMENT DU TYPE DE CHAMBRE

        private async void CmbType_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (_chargement)
                return;

            if (CmbType.SelectedItem is not TypeChambre type
                || TxtCapacite == null
                || TxtPrix == null)
                return;

            int numero = ++_numeroRechercheTarif;

            TxtCapacite.Text =
                type.Capacite.ToString();

            if (_chambreExistante != null &&
                (_chambreExistante.IdTypeChambre ==
                    type.IdTypeChambre
                 || (_chambreExistante.IdTypeChambre == null
                     && _chambreExistante.TypeChambre ==
                        type.Nom)))
            {
                TxtPrix.Text =
                    _chambreExistante.PrixParNuit.ToString();

                return;
            }

            TxtPrix.Clear();

            try
            {
                var tarifs =
                    await _tarifRepository.GetAllAsync();

                var tarif = tarifs
                    .Where(t =>
                        t.IdTypeChambre ==
                            type.IdTypeChambre

                        && t.DateDebut.Date <=
                            DateTime.Today

                        && t.DateFin.Date >=
                            DateTime.Today)

                    .OrderByDescending(t => t.DateDebut)

                    .ThenByDescending(t => t.IdTarif)

                    .FirstOrDefault();

                if (numero != _numeroRechercheTarif
                    || !IsLoaded)
                    return;

                if (CmbType.SelectedItem
                    is not TypeChambre selection
                    || selection.IdTypeChambre !=
                        type.IdTypeChambre)
                    return;

                if (tarif != null &&
                    string.IsNullOrWhiteSpace(TxtPrix.Text))
                {
                    TxtPrix.Text =
                        tarif.PrixParNuit.ToString();
                }
            }
            catch (Exception ex)
            {
                if (numero == _numeroRechercheTarif
                    && IsLoaded)
                {
                    MessageBox.Show(
                        "Erreur de chargement du tarif : "
                        + ex.Message);
                }
            }
        }

        // SELECTIONNER LE STATUT

        private void SelectionnerStatut(string statut)
        {
            foreach (ComboBoxItem item in CmbStatut.Items)
            {
                if (item.Content?.ToString() == statut)
                {
                    CmbStatut.SelectedItem = item;

                    return;
                }
            }
        }

        // RECHERCHER LE DOSSIER FRONT OFFICE

        private string ObtenirDossierImages()
        {
            DirectoryInfo? dossier =
                new DirectoryInfo(
                    AppContext.BaseDirectory);

            while (dossier != null)
            {
                string chemin = Path.Combine(
                    dossier.FullName,
                    "Hotel.FrontOffice",
                    "wwwroot");

                if (Directory.Exists(chemin))
                {
                    string images = Path.Combine(
                        chemin,
                        "images");

                    Directory.CreateDirectory(images);

                    return images;
                }

                dossier = dossier.Parent;
            }

            throw new DirectoryNotFoundException(
                "Le dossier Hotel.FrontOffice/wwwroot " +
                "est introuvable.");
        }

        // VALIDER UNE IMAGE

        private void ValiderImage(string chemin)
        {
            if (!File.Exists(chemin))
            {
                throw new FileNotFoundException(
                    "L'image sélectionnée est introuvable.");
            }

            string extension =
                Path.GetExtension(chemin)
                    .ToLowerInvariant();

            if (extension != ".jpg"
                && extension != ".jpeg"
                && extension != ".png")
            {
                throw new InvalidOperationException(
                    "Seuls les formats JPG, JPEG et PNG " +
                    "sont autorisés.");
            }

            var fichier = new FileInfo(chemin);

            if (fichier.Length == 0)
            {
                throw new InvalidOperationException(
                    "Le fichier image est vide.");
            }

            if (fichier.Length > TailleMaxImage)
            {
                throw new InvalidOperationException(
                    "La taille de l'image ne doit pas " +
                    "dépasser 5 Mo.");
            }

            using var flux = File.OpenRead(chemin);

            var decodeur = BitmapDecoder.Create(
                flux,
                BitmapCreateOptions.PreservePixelFormat,
                BitmapCacheOption.OnLoad);

            bool formatValide =
                ((extension == ".jpg" ||
                  extension == ".jpeg") &&
                    decodeur is JpegBitmapDecoder)

                || (extension == ".png" &&
                    decodeur is PngBitmapDecoder);

            if (!formatValide ||
                decodeur.Frames.Count == 0)
            {
                throw new InvalidOperationException(
                    "Le contenu du fichier ne correspond " +
                    "pas à un format image autorisé.");
            }

            var image = decodeur.Frames[0];

            if (image.PixelWidth > 8000
                || image.PixelHeight > 8000)
            {
                throw new InvalidOperationException(
                    "Les dimensions de l'image " +
                    "sont trop importantes.");
            }
        }

        // CHOISIR UNE IMAGE

        private void ChoisirImage_Click(
            object sender, RoutedEventArgs e)
        {
            var dialogue = new OpenFileDialog
            {
                Title = "Choisir une image de chambre",

                Filter =
                    "Images (*.jpg;*.jpeg;*.png)|" +
                    "*.jpg;*.jpeg;*.png",

                Multiselect = false,

                CheckFileExists = true
            };

            if (dialogue.ShowDialog() != true)
                return;

            try
            {
                ValiderImage(dialogue.FileName);

                AfficherApercu(dialogue.FileName);

                _imageSelectionnee =
                    dialogue.FileName;

                _imageSupprimee = false;

                TxtImage.Text =
                    Path.GetFileName(dialogue.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Image invalide : " + ex.Message,
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // AFFICHER L'APERÇU

        private void AfficherApercu(string chemin)
        {
            using var flux = File.OpenRead(chemin);

            var image = new BitmapImage();

            image.BeginInit();

            image.CacheOption =
                BitmapCacheOption.OnLoad;

            image.DecodePixelWidth = 800;

            image.StreamSource = flux;

            image.EndInit();

            image.Freeze();

            ImgApercu.Source = image;

            TxtAucuneImage.Visibility =
                Visibility.Collapsed;
        }

        // AFFICHER UNE IMAGE EXISTANTE

        private void AfficherImageExistante(
            string imageUrl)
        {
            ImgApercu.Source = null;

            TxtAucuneImage.Visibility =
                Visibility.Visible;

            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            try
            {
                string dossier =
                    ObtenirDossierImages();

                string chemin = Path.Combine(
                    dossier,
                    Path.GetFileName(imageUrl));

                if (File.Exists(chemin))
                {
                    AfficherApercu(chemin);
                }
                else
                {
                    TxtAucuneImage.Text =
                        "Image introuvable";
                }
            }
            catch
            {
                ImgApercu.Source = null;

                TxtAucuneImage.Text =
                    "Aperçu indisponible";

                TxtAucuneImage.Visibility =
                    Visibility.Visible;
            }
        }

        // SUPPRIMER L'IMAGE

        private void SupprimerImage_Click(
            object sender, RoutedEventArgs e)
        {
            _imageSelectionnee = null;

            _imageSupprimee = true;

            TxtImage.Clear();

            ImgApercu.Source = null;

            TxtAucuneImage.Text =
                "Aucune image sélectionnée";

            TxtAucuneImage.Visibility =
                Visibility.Visible;
        }

        // ENREGISTRER LA CHAMBRE

        private async void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (_enregistrementEnCours || _chargement)
                return;

            if (CmbType.SelectedItem
                is not TypeChambre type)
            {
                MessageBox.Show(
                    "Veuillez sélectionner un type de chambre.");

                return;
            }

            if (string.IsNullOrWhiteSpace(TxtNumero.Text)
                || !int.TryParse(
                    TxtEtage.Text, out int etage)

                || etage < 0

                || !int.TryParse(
                    TxtCapacite.Text, out int capacite)

                || capacite <= 0

                || capacite > type.Capacite

                || !decimal.TryParse(
                    TxtPrix.Text, out decimal prix)

                || prix <= 0

                || decimal.Round(prix, 2) != prix

                || CmbStatut.SelectedItem
                    is not ComboBoxItem statut)
            {
                MessageBox.Show(
                    "Veuillez remplir correctement les champs. " +
                    "Le prix doit être positif et comporter " +
                    "au maximum deux décimales.");

                return;
            }

            _enregistrementEnCours = true;

            _numeroRechercheTarif++;

            IsEnabled = false;

            string? destination = null;

            try
            {
                string imageUrl =
                    _imageSupprimee
                        ? ""
                        : _chambreExistante?.ImageUrl ?? "";

                if (_imageSelectionnee != null)
                {
                    ValiderImage(_imageSelectionnee);

                    string dossier =
                        ObtenirDossierImages();

                    string extension =
                        Path.GetExtension(
                            _imageSelectionnee)
                            .ToLowerInvariant();

                    string nomImage =
                        Guid.NewGuid().ToString("N")
                        + extension;

                    destination = Path.Combine(
                        dossier,
                        nomImage);

                    using (var source = File.OpenRead(
                        _imageSelectionnee))
                    using (var cible = new FileStream(
                        destination,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                    {
                        await source.CopyToAsync(cible);
                    }

                    ValiderImage(destination);

                    imageUrl = "/images/" + nomImage;
                }

                Chambre.Numero =
                    TxtNumero.Text.Trim();

                Chambre.Etage = etage;

                Chambre.Capacite = capacite;

                Chambre.PrixParNuit = prix;

                Chambre.Description =
                    TxtDescription.Text.Trim();

                Chambre.IdTypeChambre =
                    type.IdTypeChambre;

                Chambre.TypeChambre = type.Nom;

                Chambre.Statut =
                    statut.Content?.ToString()
                    ?? "Disponible";

                Chambre.ImageUrl = imageUrl;

                DialogResult = true;
            }
            catch (Exception ex)
            {
                if (destination != null)
                {
                    try
                    {
                        if (File.Exists(destination))
                            File.Delete(destination);
                    }
                    catch
                    {
                        System.Diagnostics.Trace.TraceWarning(
                            "Impossible de nettoyer une image.");
                    }
                }

                MessageBox.Show(
                    "Erreur : " + ex.Message);
            }
            finally
            {
                _enregistrementEnCours = false;

                IsEnabled = true;
            }
        }

        // ANNULER

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            if (_enregistrementEnCours)
                return;

            DialogResult = false;
        }
    }
}