using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using FluentExplorer.Models;
using Wpf.Ui;
using Wpf.Ui.Extensions;

namespace FluentExplorer
{
  public partial class ClientsView: UserControl
  {
    private ObservableCollection<Client> clients;
    private int prochainId = 5;
    private readonly ISnackbarService _snackbarService;

    public ClientsView(ISnackbarService snackbarService)
    {
      InitializeComponent();

      _snackbarService = snackbarService;
      clients = new ObservableCollection<Client>
            {
                new Client
                {
                    Id = 1,
                    Nom = "Dupont",
                    Prenom = "Jean",
                    Email = "jean.dupont@email.fr",
                    Ville = "Paris"
                },
                new Client
                {
                    Id = 2,
                    Nom = "Martin",
                    Prenom = "Sophie",
                    Email = "sophie.martin@email.fr",
                    Ville = "Lyon"
                },
                new Client
                {
                    Id = 3,
                    Nom = "Bernard",
                    Prenom = "Pierre",
                    Email = "pierre.bernard@email.fr",
                    Ville = "Marseille"
                },
                new Client
                {
                    Id = 4,
                    Nom = "Petit",
                    Prenom = "Marie",
                    Email = "marie.petit@email.fr",
                    Ville = "Bordeaux"
                }
            };

      dgClients.ItemsSource = clients;
    }

    private void TxtRecherche_TextChanged(object sender, TextChangedEventArgs e)
    {
      string recherche = txtRecherche.Text.ToLower();

      dgClients.ItemsSource = clients.Where(c =>
          c.Nom.ToLower().Contains(recherche) ||
          c.Prenom.ToLower().Contains(recherche) ||
          c.Email.ToLower().Contains(recherche) ||
          c.Ville.ToLower().Contains(recherche)
      ).ToList();
    }

    private void Ajouter_Click(object sender, RoutedEventArgs e)
    {
      var dialogue = new ClientDialog
      {
        Owner = Window.GetWindow(this)
      };

      if (dialogue.ShowDialog() == true)
      {
        dialogue.Client.Id = prochainId++;

        clients.Add(dialogue.Client);

        txtRecherche.Clear();
        
        dgClients.ItemsSource = clients;

        // Notification Fluent
        _snackbarService.Show("Client ajouté", $"{dialogue.Client.Prenom} {dialogue.Client.Nom} a été ajouté avec succès !");
      }
    }

    private void Modifier_Click(object sender, RoutedEventArgs e)
    {
      if (dgClients.SelectedItem is not Client client)
      {
        MessageBox.Show("Sélectionne un client.");
        return;
      }

      var dialogue = new ClientDialog(client)
      {
        Owner = Window.GetWindow(this)
      };

      if (dialogue.ShowDialog() == true)
      {
        client.Nom = dialogue.Client.Nom;
        client.Prenom = dialogue.Client.Prenom;
        client.Email = dialogue.Client.Email;
        client.Ville = dialogue.Client.Ville;

        // Actualisation du tableau
        dgClients.Items.Refresh();

        // Notification Fluent
        _snackbarService.Show(
            "Client modifié",
            $"{client.Prenom} {client.Nom} a été modifié avec succès !");
      }
    }

    private void Supprimer_Click(object sender, RoutedEventArgs e)
    {
      if (dgClients.SelectedItem is not Client client)
      {
        MessageBox.Show("Sélectionne un client.");
        return;
      }

      var resultat = MessageBox.Show(
          $"Supprimer le client {client.Nom} {client.Prenom} ?",
          "Confirmation",
          MessageBoxButton.YesNo,
          MessageBoxImage.Question);

      if (resultat == MessageBoxResult.Yes)
      {
        // Mémoriser le nom avant la suppression
        string nomClient = $"{client.Prenom} {client.Nom}";

        clients.Remove(client);
        dgClients.ItemsSource = clients;

        // Notification Fluent
        _snackbarService.Show(
            "Client supprimé",
            $"{nomClient} a été supprimé avec succès !");
      }
    }
  }
}
