namespace WarehouseMaster.Data.DTOs;

public class InventoryDetailDto
{
    public int InventoryId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public int Quantity { get; set;}
    public int ReorderLevel { get; set;}
    public bool IsBelowReorderLevel { get; set;}
}
