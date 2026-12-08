namespace P02_SalesDatabase.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public double Quantity { get; set; }
    public decimal Price { get; set; }

    // STEP 2: شيل الكومنت من السطر الجاي
    // public string? Description { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
