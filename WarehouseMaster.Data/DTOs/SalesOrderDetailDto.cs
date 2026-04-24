namespace WarehouseMaster.Data.DTOs;

public class SalesOrderDetailDto
{
    public int SOId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string? WarehouseAddress { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<SalesOrderLineDto> Lines { get; set; } = new List<SalesOrderLineDto>();
    public decimal TotalValue => Lines.Sum(line => line.LineTotal);
}