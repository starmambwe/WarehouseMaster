namespace WarehouseMaster.Data.Entities;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    // Navigation property - one customer can have many sales orders
    public ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();
}