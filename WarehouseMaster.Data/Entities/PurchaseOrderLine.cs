namespace WarehouseMaster.Data.Entities;

public class PurchaseOrderLine
{
    public int POLineId { get; set; }

    // Foreign key back to the header
    public int POId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;

    // Foreign key to Product
    public int ProductId { get; set; }
    public Product Product {get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}