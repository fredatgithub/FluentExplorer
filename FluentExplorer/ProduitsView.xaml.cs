using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using FluentExplorer.Models;
using Wpf.Ui;
using Wpf.Ui.Extensions;

namespace FluentExplorer
{
  public partial class ProduitsView: UserControl
  {
    private readonly ObservableCollection<Produit> _produits;
    private readonly ISnackbarService _snackbarService;

    public ProduitsView(SnackbarService snackbarService)
    {
      InitializeComponent();
      _snackbarService = snackbarService;
      _produits =
            [
                new() {
                    Id = 1,
                    Nom = "Ordinateur portable",
                    Categorie = "Informatique",
                    Prix = 899.00m
                },
                new() {
                    Id = 2,
                    Nom = "Écran 27 pouces",
                    Categorie = "Informatique",
                    Prix = 249.00m
                },
                new() {
                    Id = 3,
                    Nom = "Clavier mécanique",
                    Categorie = "Accessoires",
                    Prix = 89.90m
                },
                new() {
                    Id = 4,
                    Nom = "Souris sans fil",
                    Categorie = "Accessoires",
                    Prix = 39.90m
                },
                new() {
                    Id = 5,
                    Nom = "Station d'accueil",
                    Categorie = "Connectique",
                    Prix = 129.00m
                }
            ];

      lvProduits.ItemsSource = _produits;
      txtNombreProduits.Text = $"{_produits.Count} produit{Pluralize(_produits.Count)}";
      _snackbarService = snackbarService;
    }

    private void TxtRecherche_TextChanged(object sender, TextChangedEventArgs e)
    {
      string recherche = txtRecherche.Text.Trim();

      var produitsFiltres = _produits
          .Where(p =>
              p.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
              p.Categorie.Contains(recherche, StringComparison.OrdinalIgnoreCase))
          .ToList();

      lvProduits.ItemsSource = produitsFiltres;
      txtAucunProduit.Visibility = produitsFiltres.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
      txtNombreProduits.Text = $"{produitsFiltres.Count} produit{Pluralize(produitsFiltres.Count)}";
    }

    private void LvProduits_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (lvProduits.SelectedItem is Produit produit)
      {
        txtDetailNom.Text = $"Nom : {produit.Nom}";
        txtDetailCategorie.Text = $"Catégorie : {produit.Categorie}";
        txtDetailPrix.Text = $"Prix : {produit.Prix:N2} €";
      }
      else
      {
        txtDetailNom.Text = "Sélectionnez un produit";
        txtDetailCategorie.Text = "";
        txtDetailPrix.Text = "";
      }
    }

    private void Ajouter_Click(object sender, RoutedEventArgs e)
    {
      ProduitDialog dialogue = new()
      {
        Owner = Window.GetWindow(this)
      };

      if (dialogue.ShowDialog() == true)
      {
        _produits.Add(dialogue.Produit);
        txtNombreProduits.Text = $"{_produits.Count} produit{Pluralize(_produits.Count)}";

        lvProduits.ItemsSource = _produits;

        txtRecherche.Text = string.Empty;
        txtAucunProduit.Visibility = Visibility.Collapsed;
        lvProduits.Items.Refresh();
        _snackbarService.Show("Produit ajouté", $"{dialogue.Produit.Nom} a été ajouté avec succès !");
      }
    }

    private static string Pluralize(int count)
    {
      return count > 1 ? "s" : string.Empty;
    }

    private void Modifier_Click(object sender, RoutedEventArgs e)
    {
      if (lvProduits.SelectedItem is not Produit produit)
      {
        MessageBox.Show(
            "Veuillez sélectionner un produit à modifier.",
            "Modification",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        return;
      }

      ProduitDialog dialogue = new ProduitDialog(produit)
      {
        Owner = Window.GetWindow(this)
      };

      if (dialogue.ShowDialog() == true)
      {
        lvProduits.Items.Refresh();
        txtNombreProduits.Text = $"{_produits.Count} produit{Pluralize(_produits.Count)}";
        // Actualiser également les détails
        txtDetailNom.Text = $"Nom : {produit.Nom}";
        txtDetailCategorie.Text = $"Catégorie : {produit.Categorie}";
        txtDetailPrix.Text = $"Prix : {produit.Prix:N2} €";
        _snackbarService.Show("Produit modifié", $"{produit.Nom} a été modifié avec succès !");
      }
    }

    private void Supprimer_Click(object sender, RoutedEventArgs e)
    {
      if (lvProduits.SelectedItem is not Produit produit)
      {
        MessageBox.Show("Veuillez sélectionner un produit à supprimer.", "Suppression", MessageBoxButton.OK, MessageBoxImage.Information);

        return;
      }

      MessageBoxResult resultat = MessageBox.Show($"Voulez-vous vraiment supprimer le produit '{produit.Nom}' ?", "Confirmation de suppression", MessageBoxButton.YesNo, MessageBoxImage.Warning);

      if (resultat == MessageBoxResult.Yes)
      {
        _produits.Remove(produit);
        var produitsFiltres = _produits
    .Where(p =>
        p.Nom.Contains(txtRecherche.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
        p.Categorie.Contains(txtRecherche.Text.Trim(), StringComparison.OrdinalIgnoreCase))
    .ToList();

        lvProduits.ItemsSource = produitsFiltres;

        txtAucunProduit.Visibility = produitsFiltres.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        txtNombreProduits.Text = $"{produitsFiltres.Count} produit{Pluralize(produitsFiltres.Count)}";
        txtDetailNom.Text = "Sélectionnez un produit";
        txtDetailCategorie.Text = string.Empty;
        txtDetailPrix.Text = string.Empty;
        _snackbarService.Show("Produit supprimé", $"{produit.Nom} a été supprimé avec succès !");

      }
    }

    private void ActualiserListeProduits()
    {
      string recherche = txtRecherche.Text.Trim();

      var produitsFiltres = _produits
          .Where(p =>
              p.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
              p.Categorie.Contains(recherche, StringComparison.OrdinalIgnoreCase))
          .ToList();

      lvProduits.ItemsSource = produitsFiltres;

      txtNombreProduits.Text = $"{produitsFiltres.Count} produit{Pluralize(produitsFiltres.Count)}";

      txtAucunProduit.Visibility = produitsFiltres.Count == 0
          ? Visibility.Visible
          : Visibility.Collapsed;
    }
  }
}