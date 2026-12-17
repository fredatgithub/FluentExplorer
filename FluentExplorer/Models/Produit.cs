namespace FluentExplorer.Models
{
  public class Produit
  {
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nom { get; set; } = "";
    public string Categorie { get; set; } = "";
    public decimal Prix { get; set; }
  }
}
