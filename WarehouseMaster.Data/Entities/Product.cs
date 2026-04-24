namespace WarehouseMaster.Data.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Foreign key to Category
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // Foreign key to Supplier
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public decimal UnitPrice { get; set; }
    public int ReorderLevel { get; set; }

    // Navigation properties — a product appears in many places
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
    public ICollection<PurchaseOrderLine> PurchaseOrderLines { get; set; } = new List<PurchaseOrderLine>();
    public ICollection<SalesOrderLine> SalesOrderLines { get; set; } = new List<SalesOrderLine>();
}