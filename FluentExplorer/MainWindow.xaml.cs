using System.Windows;
using System.Windows.Controls;
using FluentWindow = Wpf.Ui.Controls.FluentWindow;

namespace FluentExplorer
{
  public partial class MainWindow: FluentWindow
  {
    public MainWindow()
    {
      InitializeComponent();

      // Page affichée au démarrage
      MainContent.Content = new AccueilView();
    }

    private void Accueil_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new AccueilView();
    }

    private void Clients_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new ClientsView();
    }

    private void Produits_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new TextBlock
      {
        Text = "Page Produits",
        FontSize = 28,
        Margin = new Thickness(30)
      };
    }

    private void Parametres_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new TextBlock
      {
        Text = "Page Paramètres",
        FontSize = 28,
        Margin = new Thickness(30)
      };
    }
  }
}
