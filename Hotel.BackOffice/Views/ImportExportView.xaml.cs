using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Hotel.BackOffice.Data;
using Hotel.BackOffice.Models;
using Hotel.BackOffice.Services;

namespace Hotel.BackOffice.Views
{
    public partial class ImportExportView : UserControl
    {
        private readonly ExportService exportService = new();
        private readonly ImportService importService = new();

        private readonly ChambreRepository chambreRepository = new();
        private readonly ClientRepository clientRepository = new();
        private readonly EmployeRepository employeRepository = new();
        private readonly ReservationRepository reservationRepository = new();
        private readonly PaiementRepository paiementRepository = new();
        private readonly TypeChambreRepository typeRepository = new();

        public ImportExportView()
        {
            InitializeComponent();

            BtnExporter.Click += Exporter_Click;
            BtnParcourir.Click += Parcourir_Click;
            BtnImporter.Click += Importer_Click;
            BtnModele.Click += Modele_Click;
        }

        private string Selection(ComboBox combo)
        {
            return (combo.SelectedItem as ComboBoxItem)?
                .Content?.ToString() ?? "";
        }

        private void Journal(string message)
        {
            TxtJournal.AppendText(
                $"[{DateTime.Now:HH:mm:ss}] {message}"
                + Environment.NewLine);

            TxtJournal.ScrollToEnd();
        }

        private string Prix(decimal montant)
        {
            return montant.ToString(
                "0.00",
                CultureInfo.GetCultureInfo("fr-FR"));
        }

        // EXPORTATION

        private async void Exporter_Click(
            object sender, RoutedEventArgs e)
        {
            string type = Selection(CmbExportType);

            bool excel =
                CmbExportFormat.SelectedIndex == 0;

            var dialogue = new SaveFileDialog
            {
                Filter = excel
                    ? "Fichier Excel (*.xlsx)|*.xlsx"
                    : "Fichier CSV (*.csv)|*.csv",

                FileName = type + "_" +
                    DateTime.Now.ToString("yyyyMMdd"),

                DefaultExt = excel ? ".xlsx" : ".csv",

                AddExtension = true
            };

            if (dialogue.ShowDialog() != true)
                return;

            BtnExporter.IsEnabled = false;

            try
            {
                string[] colonnes;

                var lignes = new List<string[]>();

                switch (type)
                {
                    case "Chambres":

                        colonnes = new[]
                        {
                            "Numero",
                            "TypeChambre",
                            "Etage",
                            "Capacite",
                            "PrixParNuit",
                            "Statut",
                            "Description",
                            "ImageUrl"
                        };

                        var chambres =
                            await chambreRepository.GetAllAsync();

                        foreach (var c in chambres)
                        {
                            lignes.Add(new[]
                            {
                                c.Numero,
                                c.TypeChambre,
                                c.Etage.ToString(),
                                c.Capacite.ToString(),
                                Prix(c.PrixParNuit),
                                c.Statut,
                                c.Description,
                                c.ImageUrl
                            });
                        }

                        break;

                    case "Clients":

                        colonnes = new[]
                        {
                            "Nom",
                            "Prenom",
                            "Email",
                            "Telephone",
                            "Adresse",
                            "Ville",
                            "Pays"
                        };

                        var clients =
                            await clientRepository.GetAllAsync();

                        foreach (var c in clients)
                        {
                            lignes.Add(new[]
                            {
                                c.Nom,
                                c.Prenom,
                                c.Email,
                                c.Telephone,
                                c.Adresse,
                                c.Ville,
                                c.Pays
                            });
                        }

                        break;

                    case "Employés":

                        colonnes = new[]
                        {
                            "Nom",
                            "Prenom",
                            "Email",
                            "Telephone",
                            "Poste",
                            "DateEmbauche",
                            "Statut"
                        };

                        var employes =
                            await employeRepository.GetAllAsync();

                        foreach (var emp in employes)
                        {
                            lignes.Add(new[]
                            {
                                emp.Nom,
                                emp.Prenom,
                                emp.Email,
                                emp.Telephone,
                                emp.Poste,
                                emp.DateEmbauche.ToString("dd/MM/yyyy"),
                                emp.EstActif ? "Actif" : "Inactif"
                            });
                        }

                        break;

                    case "Réservations":

                        colonnes = new[]
                        {
                            "Reference",
                            "Client",
                            "Chambre",
                            "DateArrivee",
                            "DateDepart",
                            "NombrePersonnes",
                            "MontantTotal",
                            "Statut"
                        };

                        var reservations =
                            await reservationRepository.GetAllAsync();

                        foreach (var r in reservations)
                        {
                            lignes.Add(new[]
                            {
                                r.Reference,
                                r.NomClient,
                                r.NumeroChambre,
                                r.DateArrivee.ToString("dd/MM/yyyy"),
                                r.DateDepart.ToString("dd/MM/yyyy"),
                                r.NombrePersonnes.ToString(),
                                Prix(r.MontantTotal),
                                r.Statut
                            });
                        }

                        break;

                    case "Paiements":

                        colonnes = new[]
                        {
                            "Reference",
                            "Reservation",
                            "Client",
                            "Montant",
                            "DatePaiement",
                            "ModePaiement",
                            "Statut"
                        };

                        var paiements =
                            await paiementRepository.GetAllAsync();

                        foreach (var p in paiements)
                        {
                            lignes.Add(new[]
                            {
                                p.Reference,
                                p.ReferenceReservation,
                                p.NomClient,
                                Prix(p.Montant),
                                p.DatePaiement.ToString("dd/MM/yyyy"),
                                p.ModePaiement,
                                p.Statut
                            });
                        }

                        break;

                    default:

                        throw new Exception(
                            "Type de données invalide.");
                }

                await Task.Run(() =>
                {
                    if (excel)
                    {
                        exportService.ExporterExcel(
                            dialogue.FileName,
                            type,
                            colonnes,
                            lignes);
                    }
                    else
                    {
                        exportService.ExporterCsv(
                            dialogue.FileName,
                            colonnes,
                            lignes);
                    }
                });

                TxtResultat.Text =
                    $"{lignes.Count} enregistrement(s) exporté(s).";

                Journal("Exportation réussie : " + type);

                Journal("Fichier : " + dialogue.FileName);

                MessageBox.Show(
                    "Exportation réussie.",
                    "Exportation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                TxtResultat.Text = "Échec de l'exportation.";

                Journal("Erreur : " + ex.Message);

                MessageBox.Show(ex.Message);
            }
            finally
            {
                BtnExporter.IsEnabled = true;
            }
        }

        // SELECTION DU FICHIER

        private void Parcourir_Click(
            object sender, RoutedEventArgs e)
        {
            var dialogue = new OpenFileDialog
            {
                Filter =
                    "Fichiers Excel et CSV|*.xlsx;*.csv|" +
                    "Excel (*.xlsx)|*.xlsx|" +
                    "CSV (*.csv)|*.csv"
            };

            if (dialogue.ShowDialog() == true)
            {
                TxtFichier.Text = dialogue.FileName;

                Journal("Fichier sélectionné : "
                    + dialogue.FileName);
            }
        }

        // LECTURE DES VALEURS

        private string Valeur(
            Dictionary<string, string> ligne,
            string colonne)
        {
            return ligne.TryGetValue(
                colonne, out string? valeur)
                ? valeur.Trim()
                : "";
        }

        private string Obligatoire(
            Dictionary<string, string> ligne,
            string colonne)
        {
            string valeur = Valeur(ligne, colonne);

            if (string.IsNullOrWhiteSpace(valeur))
            {
                throw new Exception(
                    "Champ obligatoire : " + colonne);
            }

            return valeur;
        }

        // IMPORTATION

        private async void Importer_Click(
            object sender, RoutedEventArgs e)
        {
            string chemin = TxtFichier.Text;

            string type = Selection(CmbImportType);

            if (!File.Exists(chemin))
            {
                MessageBox.Show(
                    "Veuillez sélectionner un fichier valide.");

                return;
            }

            if (MessageBox.Show(
                "Voulez-vous importer ces données ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question)
                != MessageBoxResult.Yes)
            {
                return;
            }

            BtnImporter.IsEnabled = false;

            int succes = 0;
            int erreurs = 0;

            try
            {
                string extension =
                    Path.GetExtension(chemin).ToLowerInvariant();

                var lignes = await Task.Run(() =>
                {
                    return extension switch
                    {
                        ".xlsx" =>
                            importService.ImporterExcel(chemin),

                        ".csv" =>
                            importService.ImporterCsv(chemin),

                        _ => throw new Exception(
                            "Format de fichier non pris en charge.")
                    };
                });

                if (lignes.Count == 0)
                {
                    MessageBox.Show("Le fichier est vide.");
                    return;
                }

                if (type == "Clients")
                {
                    var clients =
                        await clientRepository.GetAllAsync();

                    var emails = new HashSet<string>(
                        clients.Select(c => c.Email.Trim()),
                        StringComparer.OrdinalIgnoreCase);

                    for (int i = 0; i < lignes.Count; i++)
                    {
                        try
                        {
                            var ligne = lignes[i];

                            string email =
                                Obligatoire(ligne, "Email");

                            if (!System.Net.Mail.MailAddress
                                .TryCreate(email, out _))
                            {
                                throw new Exception(
                                    "Adresse e-mail invalide.");
                            }

                            if (emails.Contains(email))
                            {
                                throw new Exception(
                                    "Client déjà existant : " + email);
                            }

                            var client = new Client
                            {
                                Nom = Obligatoire(ligne, "Nom"),

                                Prenom =
                                    Obligatoire(ligne, "Prenom"),

                                Email = email,

                                Telephone =
                                    Valeur(ligne, "Telephone"),

                                Adresse =
                                    Valeur(ligne, "Adresse"),

                                Ville =
                                    Valeur(ligne, "Ville"),

                                Pays =
                                    string.IsNullOrWhiteSpace(
                                        Valeur(ligne, "Pays"))
                                        ? "Maroc"
                                        : Valeur(ligne, "Pays"),

                                DateInscription = DateTime.Now,

                                EstActif = true
                            };

                            await clientRepository
                                .AjouterAsync(client);

                            emails.Add(email);

                            succes++;
                        }
                        catch (Exception ex)
                        {
                            erreurs++;

                            Journal($"Enregistrement {i + 1} : "
                                + ex.Message);
                        }
                    }
                }
                else if (type == "Chambres")
                {
                    var chambres =
                        await chambreRepository.GetAllAsync();

                    var types =
                        await typeRepository.GetAllAsync();

                    var numeros = new HashSet<string>(
                        chambres.Select(c => c.Numero.Trim()),
                        StringComparer.OrdinalIgnoreCase);

                    for (int i = 0; i < lignes.Count; i++)
                    {
                        try
                        {
                            var ligne = lignes[i];

                            string numero =
                                Obligatoire(ligne, "Numero");

                            if (numeros.Contains(numero))
                            {
                                throw new Exception(
                                    "Chambre déjà existante : "
                                    + numero);
                            }

                            string nomType =
                                Obligatoire(ligne, "TypeChambre");

                            var typeChambre =
                                types.FirstOrDefault(t =>
                                    string.Equals(
                                        t.Nom,
                                        nomType,
                                        StringComparison
                                            .OrdinalIgnoreCase));

                            if (typeChambre == null)
                            {
                                throw new Exception(
                                    "Type de chambre inexistant : "
                                    + nomType);
                            }

                            if (!int.TryParse(
                                Obligatoire(ligne, "Etage"),
                                out int etage) || etage < 0)
                            {
                                throw new Exception(
                                    "Étage invalide.");
                            }

                            if (!int.TryParse(
                                Obligatoire(ligne, "Capacite"),
                                out int capacite) ||
                                capacite <= 0 ||
                                capacite > typeChambre.Capacite)
                            {
                                throw new Exception(
                                    "Capacité invalide.");
                            }

                            string textePrix =
                                Obligatoire(ligne, "PrixParNuit")
                                    .Replace(',', '.');

                            if (!decimal.TryParse(
                                textePrix,
                                NumberStyles.AllowDecimalPoint,
                                CultureInfo.InvariantCulture,
                                out decimal prix) ||
                                prix <= 0 ||
                                prix > 9999999999999999.99m ||
                                decimal.Round(prix, 2) != prix)
                            {
                                throw new Exception(
                                    "Prix invalide.");
                            }

                            string statut =
                                Valeur(ligne, "Statut");

                            if (string.IsNullOrWhiteSpace(statut))
                            {
                                statut = "Disponible";
                            }

                            if (statut != "Disponible" &&
                                statut != "Maintenance" &&
                                statut != "Indisponible")
                            {
                                throw new Exception(
                                    "Statut invalide.");
                            }

                            string image =
                                Valeur(ligne, "ImageUrl");

                            if (image != "" &&
                                (!image.StartsWith("/images/") ||
                                 image.Contains("..") ||
                                 image.Contains('\\')))
                            {
                                throw new Exception(
                                    "Chemin d'image invalide.");
                            }

                            var chambre = new Chambre
                            {
                                Numero = numero,

                                TypeChambre = typeChambre.Nom,

                                IdTypeChambre =
                                    typeChambre.IdTypeChambre,

                                Etage = etage,

                                Capacite = capacite,

                                PrixParNuit = prix,

                                Statut = statut,

                                Description =
                                    Valeur(ligne, "Description"),

                                ImageUrl = image
                            };

                            await chambreRepository
                                .AjouterAsync(chambre);

                            numeros.Add(numero);

                            succes++;
                        }
                        catch (Exception ex)
                        {
                            erreurs++;

                            Journal($"Enregistrement {i + 1} : "
                                + ex.Message);
                        }
                    }
                }
                else
                {
                    throw new Exception(
                        "Type d'importation invalide.");
                }

                TxtResultat.Text =
                    $"{succes} importé(s) — {erreurs} rejeté(s).";

                Journal("Importation terminée.");

                Journal("Enregistrements importés : " + succes);

                Journal("Enregistrements rejetés : " + erreurs);

                MessageBox.Show(
                    $"Importation terminée.\n\n" +
                    $"Importés : {succes}\n" +
                    $"Rejetés : {erreurs}",
                    "Résultat");
            }
            catch (Exception ex)
            {
                TxtResultat.Text =
                    $"Importation interrompue : " +
                    $"{succes} importé(s), {erreurs} rejeté(s).";

                Journal("Erreur : " + ex.Message);

                MessageBox.Show(ex.Message);
            }
            finally
            {
                BtnImporter.IsEnabled = true;
            }
        }

        // TELECHARGEMENT DU MODELE

        private void Modele_Click(
            object sender, RoutedEventArgs e)
        {
            string type = Selection(CmbImportType);

            var dialogue = new SaveFileDialog
            {
                Filter =
                    "Fichier Excel (*.xlsx)|*.xlsx|" +
                    "Fichier CSV (*.csv)|*.csv",

                FileName = "Modele_" + type,

                AddExtension = true
            };

            if (dialogue.ShowDialog() != true)
                return;

            try
            {
                string[] colonnes;

                if (type == "Chambres")
                {
                    colonnes = new[]
                    {
                        "Numero",
                        "TypeChambre",
                        "Etage",
                        "Capacite",
                        "PrixParNuit",
                        "Statut",
                        "Description",
                        "ImageUrl"
                    };
                }
                else
                {
                    colonnes = new[]
                    {
                        "Nom",
                        "Prenom",
                        "Email",
                        "Telephone",
                        "Adresse",
                        "Ville",
                        "Pays"
                    };
                }

                var lignes = new List<string[]>();

                if (Path.GetExtension(dialogue.FileName)
                    .Equals(".xlsx",
                        StringComparison.OrdinalIgnoreCase))
                {
                    exportService.ExporterExcel(
                        dialogue.FileName,
                        type,
                        colonnes,
                        lignes);
                }
                else
                {
                    exportService.ExporterCsv(
                        dialogue.FileName,
                        colonnes,
                        lignes);
                }

                Journal("Modèle téléchargé : "
                    + dialogue.FileName);

                TxtResultat.Text =
                    "Modèle créé avec succès.";

                MessageBox.Show(
                    "Modèle créé avec succès.");
            }
            catch (Exception ex)
            {
                Journal("Erreur : " + ex.Message);

                MessageBox.Show(ex.Message);
            }
        }
    }
}