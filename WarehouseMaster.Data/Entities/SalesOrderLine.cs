namespace WarehouseMaster.Data.Entities;

public class SalesOrderLine
{
    public int SOLineId { get; set; }

    // Foreign key back to header
    public int SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    
    // Foreign key to Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}