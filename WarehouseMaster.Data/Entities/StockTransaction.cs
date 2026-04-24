namespace WarehouseMaster.Data.Entities;

public class StockTransaction
{
    public int TransactionId { get; set; }

    // Foreign key to Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Foreign key to Location
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    // Positive = Stock coming in, Negative = stock going out
    public int QuantityDelta { get; set; }

    public string TransactionType { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }

    // Polymorphic reference - points to PurchaseOrder, SalesOrder, or manual adjustment
    public int ReferenceId { get; set; }
    public string? ReferenceType { get; set; }
}