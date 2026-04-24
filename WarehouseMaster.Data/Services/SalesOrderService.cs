using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WarehouseMaster.Data.DTOs;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class SalesOrderService(WarehouseMasterContext context, IConfiguration configuration)
{
    // Constructor injection - context and configuration are already provided by DI
    // No need for additional constructor or field initialization
    private readonly WarehouseMasterContext _context = context;
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found");

    // ─── READ — Dapper + Raw SQL ──────────────────────────────────────────

    // Get all sales orders as a summary list
    // Demonstrates INNER JOIN across three tables with aggregation
    public async Task<List<SalesOrderSummaryDto>> GetAllSummariesAsync()
    {
        const string sql = 
        """
            SELECT
                salesOrder.SOId,
                customer.Name AS CustomerName,
                warehouse.Name AS WarehouseName,
                salesOrder.OrderDate,
                salesOrder.Status,
                COUNT(salesOrderLine.SOLineId) AS TotalLines,
                COALESCE(SUM(salesOrderLine.Quantity), 0) AS TotalUnits,
                COALESCE(SUM(salesOrderLine.Quantity * salesOrderLine.UnitPrice), 0) AS TotalValue
            FROM
                SalesOrders AS salesOrder
                    INNER JOIN
                        Customers AS customer ON salesOrder.CustomerId = customer.Id
                    INNER JOIN
                        Warehouses AS warehouse ON salesOrder.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        SalesOrderLines AS salesOrderLine ON salesOrder.SalesOrderId = salesOrderLine.SalesOrderId
            GROUP BY
                salesOrder.SOId,
                customer.Name,
                warehouse.Name,
                salesOrder.OrderDate,
                salesOrder.Status
            ORDER BY
                salesOrder.OrderDate DESC
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<SalesOrderSummaryDto>(sql);

        return [.. results];
    }

    // Get full detail of one sales order including all its lines
    // Demonstrates multi-level JOIN with multi-mapping
    public async Task<SalesOrderDetailDto?> GetDetailAsync(int sOId)
    {
        const string sql =
        """
            SELECT
            FROM
                SalesOrders AS salesOrder
                    INNER JOIN
                        Customers AS customer ON salesOrder.CustomerId = customer.Id
                    INNER JOIN
                        Warehouses AS warehouse ON salesOrder.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        SalesOrderLines AS salesOrderLine ON salesOrder.SalesOrderId = salesOrderLine.SalesOrderId
                    LEFT JOIN
                        Products AS product ON salesOrderLine.ProductId = product.ProductId
                    LEFT JOIN
                        Categories AS category ON product.CategoryId = category.CategoryId
            WHERE
                salesOrder.SalesOrderId = @sOId
            ORDER BY
                salesOrderLine.SOLineId
        """;

        using var connection = new SqlConnection(_connectionString);
        var orderDictionary = new Dictionary<int, SalesOrderDetailDto>();

        _= await connection.QueryAsync
            <
                SalesOrderDetailDto,
                SalesOrderLineDto,
                SalesOrderDetailDto
            >
            (
                sql, (salesOrder, salesOrderLine) =>
                {
                    if (!orderDictionary.TryGetValue(salesOrder.SOId, out var existingOrder))
                    {
                        existingOrder = salesOrder;
                        orderDictionary.Add(salesOrder.SOId, existingOrder);
                    }

                    if (salesOrderLine is not null && salesOrderLine.SOLineId > 0)
                    {
                        existingOrder.Lines.Add(salesOrderLine);
                    }

                    return existingOrder;
                },
                new {SOId = sOId},
                splitOn: "SOLineId"
            );

            return orderDictionary.Values.FirstOrDefault();
    }

    // Customer order matrix — every customer paired with every warehouse
    // Shows which combinations have active orders and which don't
    // Demonstrates CROSS JOIN
    public async Task<IEnumerable<dynamic>> GetCustomerWarehouseMatrixAsync()
    {
        const string sql =
        """
            SELECT
                customer.Name AS CustomerName,
                warehouse.Name AS WarehouseName,
                COUNT(salesOrder.SOId) AS TotalOrders,
                COALESCE(SUM(salesOrderLine.Quantity * salesOrderLine.UnitPrice), 0) AS TotalValue
                    CASE
                        WHEN
                            COUNT(salesOrder.SOId) = 0
                        THEN
                            'No Orders'
                        ELSE
                            'Active'
                    END AS RelationshipStatus
            FROM
                Customers AS customer
                    CROSS JOIN
                        Warehouses AS warehouse
                    LEFT JOIN
                        SalesOrders AS salesOrder
                        ON
                        salesOrder.CustomerId = customer.CustomerId
                        AND
                        salesOrder.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        SalesOrderLines AS salesOrderLine ON salesOrderLine.SOId = salesOrder.SOId
            GROUP BY
                customer.Name,
                warehouse.Name
            ORDER BY
                customer.Name,
                warehouse.Name
        """;
        
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<dynamic>(sql);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<SalesOrder> CreateAsync
    (
        int customerId,
        int warehouseId,
        List<(int productId, int quantity, decimal UnitPrice)> salesOrderLines
    )
    {
        var salesOrder = new SalesOrder
        {
            CustomerId = customerId,
            WarehouseId = warehouseId,
            OrderDate = DateTime.UtcNow,
            Status = "Pending"
        };
        
        _context.SalesOrders.Add(salesOrder);
        await _context.SaveChangesAsync();

        foreach (var (productId, quantity, unitPrice) in salesOrderLines)
        {
            var salesOrderLine = new SalesOrderLine
            {
                SalesOrderId = salesOrder.SOId,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
            _context.SalesOrderLines.Add(salesOrderLine);
        }

        await _context.SaveChangesAsync();

        return salesOrder;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateStatusAsync(int sOId, string newStatus)
    {
        var salesOrder = await _context.SalesOrders
            .FirstOrDefaultAsync(salesOrder => salesOrder.SOId == sOId);

        if (salesOrder is null) return false;

        salesOrder.Status = newStatus;

        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int sOId)
    {
        var salesOrder = await _context.SalesOrders
            .Include(salesOrder => salesOrder.SalesOrderLines)
            .FirstOrDefaultAsync(salesOrder => salesOrder.SOId == sOId);

        if (salesOrder is null) return false;

        _context.SalesOrderLines.RemoveRange(salesOrder.SalesOrderLines);
        _context.SalesOrders.Remove(salesOrder);
        
        await _context.SaveChangesAsync();
        
        return true;
    }
}
