using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using System.Threading.Tasks;
using Hotel.BackOffice.Views;
using Hotel.BackOffice.Models;
using Serilog;
using Serilog.Events;

namespace Hotel.BackOffice
{
    public partial class App : Application
    {
        public static Utilisateur? UtilisateurConnecte
        {
            get;
            private set;
        }

        // CONFIGURATION DES LOGS

        private void ConfigurerLogs()
        {
            string dossierLogs = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "HotelManagement",
                "Logs",
                "BackOffice");

            Directory.CreateDirectory(dossierLogs);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override(
                    "Microsoft",
                    LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.File(
                    Path.Combine(
                        dossierLogs,
                        "backoffice-.log"),
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    fileSizeLimitBytes: 10 * 1024 * 1024,
                    rollOnFileSizeLimit: true,
                    shared: true)
                .CreateLogger();
        }

        // DEMARRAGE DE L'APPLICATION

        protected override void OnStartup(
            StartupEventArgs e)
        {
            try
            {
                ConfigurerLogs();

                Log.Information(
                    "Demarrage du BackOffice");

                DispatcherUnhandledException +=
                    GererErreurInterface;

                AppDomain.CurrentDomain.UnhandledException +=
                    GererErreurApplication;

                TaskScheduler.UnobservedTaskException +=
                    GererErreurTache;

                base.OnStartup(e);

                OuvrirConnexion();
            }
            catch (Exception ex)
            {
                Log.Fatal(
                    ex,
                    "Erreur au demarrage du BackOffice");

                MessageBox.Show(
                    "Impossible de demarrer l'application.",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(-1);
            }
        }

        // OUVRIR LA FENETRE DE CONNEXION

        public void OuvrirConnexion()
        {
            ShutdownMode =
                ShutdownMode.OnExplicitShutdown;

            UtilisateurConnecte = null;

            Log.Information(
                "Ouverture de la fenetre de connexion");

            var login = new LoginWindow();

            bool? resultat = login.ShowDialog();

            if (resultat == true &&
                login.UtilisateurConnecte != null)
            {
                UtilisateurConnecte =
                    login.UtilisateurConnecte;

                Log.Information(
                    "Connexion administrateur reussie");

                var fenetre = new MainWindow();

                MainWindow = fenetre;

                ShutdownMode =
                    ShutdownMode.OnMainWindowClose;

                fenetre.Show();
            }
            else
            {
                Log.Information(
                    "Fermeture de la fenetre de connexion");

                Shutdown();
            }
        }

        // DECONNEXION

        public void Deconnecter()
        {
            Log.Information(
                "Deconnexion de l'administrateur");

            ShutdownMode =
                ShutdownMode.OnExplicitShutdown;

            var ancienneFenetre = MainWindow;

            UtilisateurConnecte = null;

            MainWindow = null;

            ancienneFenetre?.Close();

            OuvrirConnexion();
        }

        // ERREURS NON GEREES DE L'INTERFACE

        private void GererErreurInterface(
            object sender,
            DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error(
                e.Exception,
                "Erreur non geree de l'interface WPF");

            MessageBox.Show(
                "Une erreur inattendue est survenue. " +
                "L'application va se fermer.",
                "Erreur",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;

            Shutdown(-1);
        }

        // ERREURS NON GEREES DE L'APPLICATION

        private void GererErreurApplication(
            object sender,
            UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                Log.Fatal(
                    exception,
                    "Erreur non geree du BackOffice");
            }
            else
            {
                Log.Fatal(
                    "Erreur inconnue du BackOffice");
            }

            if (e.IsTerminating)
            {
                Log.CloseAndFlush();
            }
        }

        // ERREURS DES TACHES ASYNCHRONES

        private void GererErreurTache(
            object? sender,
            UnobservedTaskExceptionEventArgs e)
        {
            Log.Error(
                e.Exception,
                "Erreur dans une tache asynchrone");

            e.SetObserved();
        }

        // FERMETURE DE L'APPLICATION

        protected override void OnExit(
            ExitEventArgs e)
        {
            Log.Information(
                "Fermeture du BackOffice");

            DispatcherUnhandledException -=
                GererErreurInterface;

            AppDomain.CurrentDomain.UnhandledException -=
                GererErreurApplication;

            TaskScheduler.UnobservedTaskException -=
                GererErreurTache;

            Log.CloseAndFlush();

            base.OnExit(e);
        }
    }
}