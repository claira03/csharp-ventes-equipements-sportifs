# Ventes d'équipements sportifs (C# WinForms)

Application de bureau Windows qui permet de saisir et de valider une transaction de vente d'équipements sportifs : informations du client, sport pratiqué, niveau, marque, catégorie, prix et date de livraison.
Projet d'équipe réalisé dans le cadre du cours **Développement d'applications multicouches .NET** (CCNB).

## Fonctionnalités

- Formulaire client complet : nom, prénom, adresse, code postal et téléphone (avec `MaskedTextBox`)
- **Validation des données** dans la classe métier, avec des expressions régulières :
  - code postal canadien (`A1A 1A1`)
  - numéro de téléphone (`(000) 000-0000`)
- Prix calculé automatiquement selon la **marque** et la **catégorie** (tableau 2D de prix)
- Listes de sports pratiqués et de niveaux d'athlète
- Contrôle de la date de livraison et calcul de la date de paiement
- Messages d'erreur centralisés par codes (`enum`) et gestion des exceptions
- Menu, boîte « À propos » et interface personnalisée (logo, image de fond)

## Architecture

Le projet sépare l'interface de la logique métier :

| Fichier | Rôle |
|---|---|
| `Vente D'equipement de sport.cs` | Formulaire principal (couche présentation) |
| `Transaction/Transaction.cs` | Objet métier : données de recherche, propriétés validées, messages d'erreur |
| `Types/Types.cs` | Objet métier : sports pratiqués et niveaux |
| `EquipementsGeneraleClass.cs` | Codes et messages d'erreur communs à l'application |
| `VenteEquipementSportClassDiagram.cd` | Diagramme de classes |

## Technologies

C#, .NET Framework, Windows Forms, expressions régulières, Visual Studio

## Lancer le projet

1. Ouvrir `Ventes d'equipements de sports.sln` dans Visual Studio.
2. Appuyer sur **F5** pour compiler et lancer l'application.

## Équipe

- Claira Cyntiche Nguemete
- Rebecca
