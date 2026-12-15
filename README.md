# Fluent Explorer

Fluent Explorer est une application de bureau Windows realisee avec WPF (.NET 9) et la bibliotheque WPF UI. Elle presente une interface Fluent avec une navigation latérale, un tableau de bord et des écrans de gestion.

## Fonctionnalités

- Tableau de bord avec des indicateurs pour les clients, les produits et les commandes
- Gestion des clients : recherche, ajout, modification et suppression
- Gestion des produits : recherche, ajout, modification, suppression et affichage des détails
- Navigation entre l'accueil, les clients, les produits et les paramètres
- Notifications, thème clair et composants de l'interface WPF UI

## Prérequis

- Windows
- .NET 9 SDK
- Visual Studio 2022 ou une autre IDE compatible avec WPF

## Installation

1. Cloner le dépôt :

   ```powershell
   git clone https://github.com/fredatgithub/FluentExplorer.git
   cd FluentExplorer
   ```

2. Restaurer les dépendances :

   ```powershell
   dotnet restore FluentExplorer.sln
   ```

## Lancement

Depuis Visual Studio, ouvrir `FluentExplorer.sln`, puis lancer le projet `FluentExplorer`.

Depuis PowerShell, utiliser :

```powershell
dotnet run --project FluentExplorer/FluentExplorer.csproj
```

## Technologies

- C#
- WPF
- .NET 9
- WPF UI 4.3.0
