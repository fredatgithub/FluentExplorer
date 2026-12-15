using System.Windows;
using Wpf.Ui.Controls;
using FluentExplorer.Models;

namespace FluentExplorer
{
  public partial class ProduitDialog: FluentWindow
  {
    public Produit Produit { get; private set; }

    public ProduitDialog()
    {
      InitializeComponent();

      Produit = new Produit();
    }

    public ProduitDialog(Produit produit)
    {
      InitializeComponent();

      Produit = produit;

      txtNom.Text = produit.Nom;
      txtCategorie.Text = produit.Categorie;
      txtPrix.Text = produit.Prix.ToString();
    }

    private void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
      if (string.IsNullOrWhiteSpace(txtNom.Text))
      {
        System.Windows.MessageBox.Show("Le nom du produit est obligatoire.");
        return;
      }

      if (string.IsNullOrWhiteSpace(txtCategorie.Text))
      {
        System.Windows.MessageBox.Show("La catégorie est obligatoire.");
        return;
      }

      // replace dot with comma for decimal parsing
      txtPrix.Text = txtPrix.Text.Replace('.', ',');
      if (!decimal.TryParse(txtPrix.Text, out decimal prix) || prix < 0)
      {
        System.Windows.MessageBox.Show("Veuillez saisir un prix valide.");
        return;
      }

      Produit.Nom = txtNom.Text.Trim();
      Produit.Categorie = txtCategorie.Text.Trim();
      Produit.Prix = prix;
      DialogResult = true;
    }
  }
}