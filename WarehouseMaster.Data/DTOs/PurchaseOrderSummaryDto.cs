namespace WarehouseMaster.Data.DTOs;

public class PurchaseOrderSummaryDto
{
    public int POId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set;}
    public string Status { get; set; } = string.Empty;
    public int TotalLines { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
}