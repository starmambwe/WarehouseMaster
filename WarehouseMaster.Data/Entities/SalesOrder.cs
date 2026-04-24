namespace WarehouseMaster.Data.Entities;

public class SalesOrder
{
    public int SOId { get; set; }
    
    // Foreign key to Customer
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    
    // Foreign key to Warehouse
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    
    // Navigation property - one sales order can have many sales order lines
    public ICollection<SalesOrderLine> SalesOrderLines { get; set; } = new List<SalesOrderLine>();
}