# HotelManagement – Système de gestion hôtelière

## Présentation du projet

HotelManagement est une application de gestion hôtelière développée dans le cadre d'un mini-projet académique à l'EMSI.

Le système est composé de deux applications complémentaires partageant une base de données SQL Server.

## FrontOffice

Application web destinée aux clients :

- Création de compte et authentification.
- Consultation des chambres.
- Recherche, filtrage et tri des chambres.
- Vérification des disponibilités.
- Réservation en ligne.
- Calcul automatique du montant du séjour.
- Consultation et annulation des réservations.
- Téléchargement du bon de réservation PDF avec QR Code.
- Notifications par email.

## BackOffice

Application Desktop destinée aux administrateurs :

- Authentification sécurisée.
- Tableau de bord et statistiques.
- Gestion des chambres.
- Gestion des types de chambres et des tarifs.
- Gestion des disponibilités.
- Gestion des clients.
- Gestion des employés.
- Gestion des réservations.
- Gestion des paiements.
- Gestion des alertes.
- Importation et exportation Excel et CSV.
- Génération de documents PDF et QR Codes.

## Technologies utilisées

- C#
- .NET 10
- ASP.NET Core MVC
- WPF
- SQL Server LocalDB
- Entity Framework Core
- ADO.NET
- ASP.NET Core Identity
- HTML, CSS, JavaScript et Bootstrap
- QuestPDF
- QRCoder
- MailKit
- ClosedXML
- CsvHelper
- Serilog
- Visual Studio
- GitHub
- StarUML

## Structure du projet

- Hotel.FrontOffice : application web destinée aux clients.
- Hotel.BackOffice : application Desktop d'administration.
- Database.sql : script de création de la base de données.
- HotelManagement.slnx : solution principale Visual Studio.

## Prérequis

- Windows 10 ou Windows 11.
- Visual Studio compatible avec .NET 10.
- SDK .NET 10.
- SQL Server LocalDB.
- Outils de développement ASP.NET et Desktop .NET.

## Installation

1. Télécharger le projet depuis GitHub avec Code > Download ZIP.
2. Extraire le dossier téléchargé.
3. Ouvrir HotelManagement.slnx dans Visual Studio.
4. Restaurer les packages NuGet.
5. Créer la base de données à partir de Database.sql.
6. Vérifier les chaînes de connexion des deux applications.
7. Exécuter le script Triggers.sql situé dans Hotel.FrontOffice.
8. Configurer les paramètres administrateur avec User Secrets.
9. Démarrer le FrontOffice pour initialiser les rôles et le compte administrateur.
10. Ajouter les données initiales nécessaires, notamment les types de chambres et les chambres.

## Configuration des paramètres confidentiels

Les mots de passe ne sont pas inclus dans le dépôt GitHub.

Dans Hotel.FrontOffice, utiliser Manage User Secrets pour configurer :

- AdminSettings:Email
- AdminSettings:Password

Les paramètres SMTP doivent également être configurés localement pour activer les notifications par email.

## Exécution

### FrontOffice

Sélectionner Hotel.FrontOffice comme projet de démarrage, puis lancer l'application.

### BackOffice

Sélectionner Hotel.BackOffice comme projet de démarrage, puis lancer l'application.

Les deux applications doivent utiliser la même base de données.

## État du projet

Les fonctionnalités principales sont développées.

Les tests finaux, la validation des notifications par email et la gestion des comptes individuels des employés restent à finaliser.

L'installation sur un autre ordinateur reste à valider.

## Contexte académique

- Établissement : EMSI Marrakech.
- Filière : Informatique et Réseaux.
- Module : Développement .NET.
- Année universitaire : 2026-2027.
- Projet réalisé en groupe.

## Documentation technique

- https://learn.microsoft.com/dotnet/
- https://learn.microsoft.com/aspnet/core/
- https://learn.microsoft.com/ef/core/
- https://learn.microsoft.com/sql/
