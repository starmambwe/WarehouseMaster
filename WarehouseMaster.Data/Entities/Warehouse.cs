namespace WarehouseMaster.Data.Entities;

public class Warehouse
{
    public int WarehouseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }

    // Navigation properties - one Warehouse has many Locations, PurchaseOrders and SalesOrders
    public ICollection<Location> Locations { get; set; } = new List<Location>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    public ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
}
