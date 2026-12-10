using System.Windows;

namespace FluentExplorer
{
  /// <summary>
  /// Logique d'interaction pour ProduitDialog.xaml
  /// </summary>
  public partial class ProduitDialog: Wpf.Ui.Controls.FluentWindow
  {
    public ProduitDialog()
    {
      InitializeComponent();
    }

    private void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
      MessageBox.Show(
          "Le bouton Enregistrer fonctionne !",
          "Produit");
    }
  }
}
