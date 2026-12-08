
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FluentExplorer.Models;

namespace FluentExplorer
{
  public partial class ClientsView: UserControl
  {
    private ObservableCollection<Client> clients;

    public ClientsView()
    {
      InitializeComponent();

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

    private void txtRecherche_TextChanged(
        object sender, TextChangedEventArgs e)
    {
      string recherche = txtRecherche.Text.ToLower();

      dgClients.ItemsSource = clients.Where(c =>
          c.Nom.ToLower().Contains(recherche) ||
          c.Prenom.ToLower().Contains(recherche) ||
          c.Email.ToLower().Contains(recherche) ||
          c.Ville.ToLower().Contains(recherche)
      ).ToList();
    }

    private void Ajouter_Click(
        object sender, RoutedEventArgs e)
    {
      MessageBox.Show("Fonction Ajouter à développer.");
    }

    private void Modifier_Click(
        object sender, RoutedEventArgs e)
    {
      MessageBox.Show("Fonction Modifier à développer.");
    }

    private void Supprimer_Click(
        object sender, RoutedEventArgs e)
    {
      MessageBox.Show("Fonction Supprimer à développer.");
    }
  }
}
