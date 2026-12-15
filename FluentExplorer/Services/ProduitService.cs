using System.Collections.Generic;
using FluentExplorer.Models;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FluentExplorer.Services
{
  public class ProduitService
  {
    private readonly string _cheminFichier = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "produits.json");
    private readonly string _cheminFichierTemporaire;
    private readonly JsonSerializerOptions _optionsJson = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public ProduitService()
    {
      _cheminFichierTemporaire = _cheminFichier + ".tmp";
    }

    private bool CreerDossierSiNecessaire()
    {
      try
      {
        string? dossier = Path.GetDirectoryName(_cheminFichier);

        if (!string.IsNullOrEmpty(dossier))
        {
          Directory.CreateDirectory(dossier);
        }

        return true;
      }
      catch (UnauthorizedAccessException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Accès refusé : {exception.Message}");
      }
      catch (IOException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur d'entrée/sortie : {exception.Message}");
      }
      catch (Exception exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur inattendue : {exception.Message}");
      }

      return false;
    }

    public bool SauvegarderProduits(List<Produit> produits)
    {
      try
      {
        if (!CreerDossierSiNecessaire())
        {
          return false;
        }

        string json = JsonSerializer.Serialize(produits, _optionsJson);

        File.WriteAllText(_cheminFichierTemporaire, json);
        if (File.Exists(_cheminFichier))
        {
          File.Replace(_cheminFichierTemporaire, _cheminFichier, null);
        }
        else
        {
          File.Move(_cheminFichierTemporaire, _cheminFichier);
        }

        return true;
      }
      catch (UnauthorizedAccessException exception)
      {
        System.Diagnostics.Debug.WriteLine(
            $"Accès refusé : {exception.Message}");
      }
      catch (IOException exception)
      {
        System.Diagnostics.Debug.WriteLine(
            $"Erreur d'écriture : {exception.Message}");
      }
      catch (Exception exception)
      {
        System.Diagnostics.Debug.WriteLine(
            $"Erreur inattendue : {exception.Message}");
      }

      return false;
    }

    public List<Produit> ChargerProduits()
    {
      try
      {
        if (!File.Exists(_cheminFichier))
        {
          return new List<Produit>();
        }

        string json = File.ReadAllText(_cheminFichier);

        List<Produit>? produits = JsonSerializer.Deserialize<List<Produit>>(json, _optionsJson);

        return produits ?? new List<Produit>();
      }
      catch (UnauthorizedAccessException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Accès refusé : {exception.Message}");
      }
      catch (IOException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur de lecture : {exception.Message}");
      }
      catch (JsonException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur de format JSON : {exception.Message}");
      }
      catch (Exception exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur inattendue : {exception.Message}");
      }

      return new List<Produit>();
    }
  }
}