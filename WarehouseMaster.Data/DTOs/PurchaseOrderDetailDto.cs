namespace WarehouseMaster.Data.DTOs;

public class PurchaseOrderDetailDto
{
    public int POId { get; set;}
    public string SupplierName { get; set;} = string.Empty;
    public string? SupplierContactName { get; set; }
    public string SupplierEmail { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string? WarehouseAddress { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<PurchaseOrderLineDto> PurchaseOrderLines { get; set; } = new List<PurchaseOrderLineDto>();
    public decimal TotalValue => PurchaseOrderLines.Sum(purchaseOrderLine => purchaseOrderLine.LineTotal);
}
