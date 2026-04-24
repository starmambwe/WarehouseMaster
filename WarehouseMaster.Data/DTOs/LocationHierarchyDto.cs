namespace WarehouseMaster.Data.DTOs;

public class LocationHierarchyDto
{
    public int LocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public int Depth { get; set; }
    public int? ParentLocationId { get; set; }
    public int TotalStock { get; set; }
}