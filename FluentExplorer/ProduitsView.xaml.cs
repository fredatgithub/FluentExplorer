using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using FluentExplorer.Models;
using Wpf.Ui;
using Wpf.Ui.Extensions;
using FluentExplorer.Services;
using System.Text.Json;

namespace FluentExplorer
{
  public partial class ProduitsView: UserControl
  {
    private ObservableCollection<Produit> _produits = [];
    private readonly ISnackbarService _snackbarService;
    private bool _chargementEnCours = false;
    private readonly ProduitService _produitService = new();

    public ProduitsView(ISnackbarService snackbarService)
    {
      InitializeComponent();

      _snackbarService = snackbarService;
      progressChargement.Visibility = Visibility.Visible;

      ChargerProduitsAsync();
    }

    private async void ChargerProduitsAsync()
    {
      if (_chargementEnCours)
      {
        return;
      }

      _chargementEnCours = true;

      AfficherChargement(true);

      try
      {
        await Task.Delay(2000);
        List<Produit> produitsCharges = _produitService.ChargerProduits();

        if (!_produitService.ExisteFichierProduits())
        {
          produitsCharges =
          [
              new Produit { Id = Guid.NewGuid(), Nom = "Ordinateur portable", Categorie = "Informatique", Prix = 899.00m },
              new Produit { Id = Guid.NewGuid(), Nom = "Écran 27 pouces", Categorie = "Informatique", Prix = 249.00m },
              new Produit { Id = Guid.NewGuid(), Nom = "Clavier mécanique", Categorie = "Accessoires", Prix = 89.90m },
              new Produit { Id = Guid.NewGuid(), Nom = "Souris sans fil", Categorie = "Accessoires", Prix = 39.90m },
              new Produit { Id = Guid.NewGuid(), Nom = "Station d'accueil", Categorie = "Connectique", Prix = 129.00m }
          ];

          _produitService.SauvegarderProduits(produitsCharges);
        }

        _produits = new ObservableCollection<Produit>(produitsCharges);
        ActualiserListeProduits();

        if (_produitService.FichierRestaureDepuisSauvegarde)
        {
          _snackbarService.Show("Sauvegarde restaurée", "Le fichier produits.json était invalide. Les données ont été récupérées depuis le fichier .bak.");
        }
        else
        {
          _snackbarService.Show("Chargement terminé", $"{_produits.Count} produit{Pluralize(_produits.Count)} chargé{Pluralize(_produits.Count)} avec succès !");
        }
      }
      catch (JsonException exception)
      {
        _snackbarService.Show("Fichier JSON invalide", "Le fichier produits.json est corrompu ou son format est incorrect.");
        System.Diagnostics.Debug.WriteLine(exception.Message);
        txtNombreProduits.Text = "0 produit";
      }
      catch (Exception exception)
      {
        _snackbarService.Show("Erreur de chargement", exception.Message);
      }
      finally
      {
        _chargementEnCours = false;
        AfficherChargement(false);
      }
    }

    private void TxtRecherche_TextChanged(object sender, TextChangedEventArgs e)
    {
      ActualiserListeProduits();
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

        bool sauvegardeReussie = _produitService.SauvegarderProduits([.. _produits]);

        if (!sauvegardeReussie)
        {
          _produits.Remove(dialogue.Produit);
          ActualiserListeProduits();

          _snackbarService.Show("Ajout annulé", $"La sauvegarde a échoué : {_produitService.DernierMessageErreur}");
          return;
        }

        lvProduits.ItemsSource = _produits;
        txtRecherche.Text = string.Empty;
        txtAucunProduit.Visibility = Visibility.Collapsed;
        lvProduits.Items.Refresh();

        _snackbarService.Show("Produit ajouté", $"{dialogue.Produit.Nom} a été ajouté et enregistré avec succès !");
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
        MessageBox.Show("Veuillez sélectionner un produit à modifier.", "Modification", MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }

      string ancienNom = produit.Nom;
      string ancienneCategorie = produit.Categorie;
      decimal ancienPrix = produit.Prix;

      ProduitDialog dialogue = new(produit)
      {
        Owner = Window.GetWindow(this)
      };

      if (dialogue.ShowDialog() == true)
      {
        lvProduits.Items.Refresh();
        bool sauvegardeReussie = _produitService.SauvegarderProduits(_produits.ToList());

        if (!sauvegardeReussie)
        {
          // Restaurer les anciennes valeurs
          produit.Nom = ancienNom;
          produit.Categorie = ancienneCategorie;
          produit.Prix = ancienPrix;

          // Actualiser l'affichage
          ActualiserListeProduits();
          lvProduits.Items.Refresh();

          txtDetailNom.Text = $"Nom : {produit.Nom}";
          txtDetailCategorie.Text = $"Catégorie : {produit.Categorie}";
          txtDetailPrix.Text = $"Prix : {produit.Prix:N2} €";

          _snackbarService.Show("Modification annulée", $"La sauvegarde a échoué : {_produitService.DernierMessageErreur}. Les anciennes valeurs ont été restaurées.");
        }
        else
        {
          _snackbarService.Show("Produit modifié", $"{produit.Nom} a été modifié et enregistré avec succès !");
        }

        ActualiserListeProduits();
        txtNombreProduits.Text = $"{_produits.Count} produit{Pluralize(_produits.Count)}";
        // Actualiser également les détails
        txtDetailNom.Text = $"Nom : {produit.Nom}";
        txtDetailCategorie.Text = $"Catégorie : {produit.Categorie}";
        txtDetailPrix.Text = $"Prix : {produit.Prix:N2} €";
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
        int anciennePosition = _produits.IndexOf(produit);
        _produits.Remove(produit);
        bool sauvegardeReussie = _produitService.SauvegarderProduits(_produits.ToList());

        if (!sauvegardeReussie)
        {
          // Réinsérer le produit à sa position initiale
          _produits.Insert(anciennePosition, produit);

          // Actualiser l'affichage
          ActualiserListeProduits();

          lvProduits.SelectedItem = produit;

          _snackbarService.Show("Suppression annulée", $"La sauvegarde a échoué : {_produitService.DernierMessageErreur}. Le produit a été restauré.");
        }
        else
        {
          _snackbarService.Show("Produit supprimé", $"{produit.Nom} a été supprimé et la modification a été enregistrée avec succès !");
        }

        ActualiserListeProduits();
        txtDetailNom.Text = "Sélectionnez un produit";
        txtDetailCategorie.Text = string.Empty;
        txtDetailPrix.Text = string.Empty;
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

      txtAucunProduit.Visibility = produitsFiltres.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void AfficherChargement(bool afficher)
    {
      progressChargement.Visibility = afficher ? Visibility.Visible : Visibility.Collapsed;
      txtChargement.Visibility = afficher ? Visibility.Visible : Visibility.Collapsed;
      lvProduits.IsEnabled = !afficher;
    }

    private void Actualiser_Click(object sender, RoutedEventArgs e)
    {
      var resultat = MessageBox.Show("Voulez-vous vraiment recharger les produits ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

      if (resultat == MessageBoxResult.Yes)
      {
        ChargerProduitsAsync();
      }
    }
  }
}