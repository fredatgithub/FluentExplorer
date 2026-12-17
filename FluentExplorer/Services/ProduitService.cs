using System.IO;
using System.Text.Json;
using FluentExplorer.Models;

namespace FluentExplorer.Services
{
  public class ProduitService
  {
    private readonly string _cheminFichier = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "produits.json");
    private readonly string _cheminFichierTemporaire;
    private readonly string _cheminFichierSauvegarde;
    private readonly JsonSerializerOptions _optionsJson = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public string DernierMessageErreur { get; private set; } = string.Empty;
    public bool FichierRestaureDepuisSauvegarde { get; private set; } = false;

    public ProduitService()
    {
      _cheminFichierTemporaire = _cheminFichier + ".tmp";
      _cheminFichierSauvegarde = _cheminFichier + ".bak";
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
      DernierMessageErreur = string.Empty;
      try
      {
        if (!CreerDossierSiNecessaire())
        {
          return false;
        }

        string json = JsonSerializer.Serialize(produits, _optionsJson);
        NettoyerFichierTemporaire();
        File.WriteAllText(_cheminFichierTemporaire, json, System.Text.Encoding.UTF8);
        if (File.Exists(_cheminFichier))
        {
          File.Replace(_cheminFichierTemporaire, _cheminFichier, _cheminFichier + ".bak");
        }
        else
        {
          File.Move(_cheminFichierTemporaire, _cheminFichier);
        }

        return true;
      }
      catch (UnauthorizedAccessException exception)
      {
        DernierMessageErreur = $"Accès refusé : {exception.Message}";

        System.Diagnostics.Debug.WriteLine($"ProduitService.SauvegarderProduits : {DernierMessageErreur}");
      }
      catch (IOException exception)
      {
        DernierMessageErreur = $"Erreur d'écriture : {exception.Message}";

        System.Diagnostics.Debug.WriteLine($"ProduitService.SauvegarderProduits : {DernierMessageErreur}");
      }
      catch (Exception exception)
      {
        DernierMessageErreur = $"Erreur inattendue : {exception.Message}";

        System.Diagnostics.Debug.WriteLine($"ProduitService.SauvegarderProduits : {DernierMessageErreur}");
      }

      NettoyerFichierTemporaire();
      return false;
    }

    public List<Produit> ChargerProduits()
    {
      FichierRestaureDepuisSauvegarde = false;
      DernierMessageErreur = string.Empty;

      try
      {
        // 1. Essayer de charger le fichier principal
        if (File.Exists(_cheminFichier))
        {
          try
          {
            return LireFichierProduits(_cheminFichier);
          }
          catch (JsonException exception)
          {
            System.Diagnostics.Debug.WriteLine($"JSON principal invalide : {exception.Message}");
          }
        }
        else if (!File.Exists(_cheminFichierSauvegarde))
        {
          // Première utilisation : aucun fichier disponible
          return [];
        }

        // 2. Essayer le fichier de sauvegarde
        if (File.Exists(_cheminFichierSauvegarde))
        {
          List<Produit> produits = LireFichierProduits(_cheminFichierSauvegarde);

          // 3. Restaurer le fichier principal
          File.Copy(_cheminFichierSauvegarde, _cheminFichier, true);
          FichierRestaureDepuisSauvegarde = true;
          System.Diagnostics.Debug.WriteLine("Fichier produits.json restauré depuis le fichier .bak.");

          return produits;
        }

        return [];
      }
      catch (UnauthorizedAccessException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Accès refusé : ProduitService.ChargerProduits : {exception.Message}");
      }
      catch (IOException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur de lecture : ProduitService.ChargerProduits : {exception.Message}");
      }
      catch (JsonException exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur de format JSON : ProduitService.ChargerProduits : {exception.Message}");

        throw;
      }
      catch (Exception exception)
      {
        System.Diagnostics.Debug.WriteLine($"Erreur inattendue : ProduitService.ChargerProduits : {exception.Message}");
      }

      return [];
    }

    private void NettoyerFichierTemporaire()
    {
      try
      {
        if (File.Exists(_cheminFichierTemporaire))
        {
          File.Delete(_cheminFichierTemporaire);
        }
      }
      catch (Exception exception)
      {
        System.Diagnostics.Debug.WriteLine($"Impossible de supprimer le fichier temporaire : {exception.Message}");
      }
    }

    public bool ExisteFichierProduits()
    {
      return File.Exists(_cheminFichier);
    }

    private List<Produit> LireFichierProduits(string chemin)
    {
      string json = File.ReadAllText(chemin);

      List<Produit> produits = JsonSerializer.Deserialize<List<Produit>>(json, _optionsJson) ?? [];

      if (!VerifierProduits(produits))
      {
        throw new JsonException("Le fichier contient des produits incomplets ou invalides.");
      }

      if (!VerifierIntegriteGuid(produits))
      {
        throw new JsonException("Le fichier contient des GUID vides ou des GUID en double.");
      }

      return produits;
    }

    private static bool VerifierGuid(List<Produit> produits)
    {
      return produits.All(p => p.Id != Guid.Empty);
    }

    private static bool VerifierGuidUniques(List<Produit> produits)
    {
      return produits.Select(p => p.Id).Distinct().Count() == produits.Count;
    }

    private static bool VerifierIntegriteGuid(List<Produit> produits)
    {
      return VerifierGuid(produits) && VerifierGuidUniques(produits);
    }

    private static bool VerifierProduit(Produit produit)
    {
      return produit != null
          && !string.IsNullOrWhiteSpace(produit.Nom)
          && !string.IsNullOrWhiteSpace(produit.Categorie)
          && produit.Prix >= 0;
    }

    private static bool VerifierProduits(List<Produit> produits)
    {
      return produits.All(VerifierProduit);
    }
  }
}