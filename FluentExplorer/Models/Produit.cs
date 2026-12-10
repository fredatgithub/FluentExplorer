namespace FluentExplorer.Models
{
  public class Produit
  {
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Categorie { get; set; } = "";
    public decimal Prix { get; set; }
  }
}
