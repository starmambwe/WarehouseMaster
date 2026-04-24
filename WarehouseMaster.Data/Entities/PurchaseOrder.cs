namespace WarehouseMaster.Data.Entities;

public class PurchaseOrder
{
    public int POId { get; set; }

    // Foreign key to Supplier
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    // Foreign key to Warehouse
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    
    // Navigation property - one PurchaseOrder has many PurchaseOrderLines
    public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
}