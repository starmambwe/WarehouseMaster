namespace WarehouseMaster.Data.Entities;

public class Inventory
{
    public int InventoryId { get; set; }

    // Foreign key to Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Foreign key to Location
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    // Quantity in Inventory
    public int Quantity { get; set; }
}
