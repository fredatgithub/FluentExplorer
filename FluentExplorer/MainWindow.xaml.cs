using System.Windows;
using System.Windows.Controls;
using FluentWindow = Wpf.Ui.Controls.FluentWindow;
using Wpf.Ui;
using Wpf.Ui.Extensions;

namespace FluentExplorer
{
  public partial class MainWindow: FluentWindow
  {
    private readonly SnackbarService _snackbarService = new();

    public MainWindow()
    {
      InitializeComponent();
      _snackbarService.SetSnackbarPresenter(SnackbarHost);
      Loaded += (_, _) =>
      {
        _snackbarService.Show("Test Snackbar", "Les notifications Fluent fonctionnent !");
      };
      
      // Page affichée au démarrage
      MainContent.Content = new AccueilView();
    }

    private void Accueil_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new AccueilView();
    }

    private void Clients_Click(object sender, RoutedEventArgs e)  
    {
      MainContent.Content = new ClientsView(_snackbarService);
    }

    private void Produits_Click(object sender, RoutedEventArgs e)
    {
      MainContent.Content = new ProduitsView(_snackbarService);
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

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
      Application.Current.Shutdown();
    }
  }
}
