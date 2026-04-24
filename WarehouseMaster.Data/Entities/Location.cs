namespace WarehouseMaster.Data.Entities;

public class Location
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Foreign key to Warehouse - every Location belongs to a Warehouse
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    // Self-referencing relationship for hierarchical locations - a location can be inside another location
    public int? ParentLocationId { get; set; }
    public Location? ParentLocation { get; set; }

    // Navigation property - a location can contain many child locations
    public ICollection<Location> ChildLocations { get; set; } = new List<Location>();

    // Navigation properties for other relationships
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
