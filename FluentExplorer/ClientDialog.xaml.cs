using System.Windows;
using FluentExplorer.Models;

namespace FluentExplorer
{
  public partial class ClientDialog: Wpf.Ui.Controls.FluentWindow
  {
    public Client Client { get; private set; }

    public ClientDialog(Client client = null)
    {
      InitializeComponent();

      Client = client == null
          ? new Client()
          : new Client
          {
            Id = client.Id,
            Nom = client.Nom,
            Prenom = client.Prenom,
            Email = client.Email,
            Ville = client.Ville
          };

      if (client != null)
      {
        txtTitre.Text = "Modifier un client";

        txtNom.Text = Client.Nom;
        txtPrenom.Text = Client.Prenom;
        txtEmail.Text = Client.Email;
        txtVille.Text = Client.Ville;
      }
    }

    private void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
      if (string.IsNullOrWhiteSpace(txtNom.Text) ||
          string.IsNullOrWhiteSpace(txtPrenom.Text))
      {
        MessageBox.Show(
            "Le nom et le prénom sont obligatoires.",
            "Validation",
            MessageBoxButton.OK,
            MessageBoxImage.Warning);

        return;
      }

      Client.Nom = txtNom.Text.Trim();
      Client.Prenom = txtPrenom.Text.Trim();
      Client.Email = txtEmail.Text.Trim();
      Client.Ville = txtVille.Text.Trim();

      DialogResult = true;
    }
  }
}
