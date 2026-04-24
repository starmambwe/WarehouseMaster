using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WarehouseMaster.Data.DTOs;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class PurchaseOrderService(WarehouseMasterContext context, IConfiguration configuration)
{
    private readonly WarehouseMasterContext _context = context;
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found.");
    
    // ─── READ — Dapper + Raw SQL ──────────────────────────────────────────

    // Get all purchase orders as a summary list
    // Demonstrates INNER JOIN across three tables with aggregation
    public async Task<List<PurchaseOrderSummaryDto>> GetAllSummariesAsync()
    {
        const string sql =
        """
            SELECT
                purchaseOrder.POId,
                supplier.Name AS SupplierName,
                warehouse.Name AS WarehouseName,
                purchaseOrder.OrderDate,
                purchaseOrder.Status,
                COUNT(purchaseOrderLine.POId) AS TotalLines,
                COALESCE(SUM(purchaseOrderLine.Quantity), 0) AS TotalUnits,
                COALESCE(SUM(purchaseOrderLine.Quantity * purchaseOrderLine.UnitPrice), 0) AS TotalValue
            FROM
                PurchaseOrders AS purchaseOrder
                    INNER JOIN
                        Suppliers AS supplier
                            ON purchaseOrder.SupplierId = supplier.SupplierId
                    INNER JOIN
                        Warehouses AS Warehouse
                            ON purchaseOrder.WarehouseId = Warehouse.WarehouseId
                    INNER JOIN
                        PurchaseOrderLines AS purchaseOrderLine
                            ON purchaseOrder.POId = purchaseOrderLine.POId
            GROUP BY
                purchaseOrder.POId,
                supplier.Name,
                warehouse.Name,
                purchaseOrder.OrderDate,
                purchaseOrder.Status
            ORDER BY
                purchaseOrder.OrderDate DESC
        """;

        using var connection = new SqlConnection(_connectionString);
        var results = await connection.QueryAsync<PurchaseOrderSummaryDto>(sql);

        return [.. results];
    }

    // Get full detail of one purchase order including all its lines
    // Demonstrates multi-level INNER JOIN with a parameterised query
    public async Task<PurchaseOrderDetailDto?> GetDetailAsync(int pOId)
    {
        const string sql =
        """
            SELECT
                purchaseOrder.POId,
                supplier.Name           AS SupplierName,
                supplier.ContactName    AS SupplierContactName,
                supplier.Email          AS SupplierEmail,
                warehouse.Name          AS WarehouseName,
                warehouse.Address       AS WarehouseAddress,
                purchaseOrder.OrderDate,
                purchaseOrder.Status,
                purchaseOrderLine.POLineId,
                product.Name            AS ProductName,
                category.Name           AS CategoryName,
                purchaseOrderLine.Quantity,
                purchaseOrderLine.UnitPrice
            FROM
                PurchaseOrders AS purchaseOrder
                    INNER JOIN
                        Suppliers AS supplier
                            ON purchaseOrder.SupplierId = supplier.SupplierId
                    INNER JOIN
                        Warehouses AS warehouse
                            ON purchaseOrder.WarehouseId = warehouse.WarehouseId
                    LEFT JOIN
                        PurchaseOrderLines AS purchaseOrderLine
                            ON purchaseOrder.POId = purchaseOrderLine.POId
                    LEFT JOIN
                        Products AS product
                            ON purchaseOrderLine.ProductId = product.ProductId
                    LEFT JOIN
                        Categories AS category
                            ON product.CategoryId = category.CategoryId
            WHERE
                purchaseOrder.POId = @POId
            ORDER BY
                purchaseOrderLine.POLineId;
        """;

        using var connection = new SqlConnection(_connectionString);

        // Dapper multi-mapping - splits one flat row into header + line objects
        var orderDictionary = new Dictionary<int, PurchaseOrderDetailDto>();

        await connection.QueryAsync
            <
                PurchaseOrderDetailDto,
                PurchaseOrderLineDto,
                PurchaseOrderDetailDto
            >
            (
                sql,
                (purchaseOrder, purchaseOrderLine) =>
                {
                    // If we haven't seen this order yet, add it to the dictionary
                    if (!orderDictionary.TryGetValue(purchaseOrder.POId, out var existingPurchaseOrder))
                    {
                        existingPurchaseOrder = purchaseOrder;
                        orderDictionary.Add(purchaseOrder.POId, existingPurchaseOrder);
                    }
                    
                    // If the line is not null, add it to the order's lines collection
                    if (purchaseOrderLine?.POLineId > 0)
                    {
                        existingPurchaseOrder.PurchaseOrderLines.Add(purchaseOrderLine);
                    }

                    return existingPurchaseOrder;
                },
                new { POId = pOId },
                splitOn: "POLineId"
            );

        return orderDictionary.Values.FirstOrDefault();
    }

    // Supplier reconciliation — shows all suppliers and all orders
    // Demonstrates FULL OUTER JOIN
    public async Task<IEnumerable<dynamic>> GetSupplierReconciliationAsync()
    {
        const string sql =
        """
            SELECT
                COALESCE(supplier.Name, 'UNKNOWN SUPPLIER') AS SupplierName,
                purchaseOrder.POId,
                purchaseOrder.OrderDate,
                purchaseOrder.Status,
                    CASE
                        WHEN
                            supplier.SupplierId IS NULL
                        THEN
                            'Orphaned Order'
                        WHEN
                            purchaseOrder.POId IS NULL
                        THEN
                            'No Orders Placed'
                        ELSE
                            'Matched'
                    END AS ReconciliationStatus
            FROM
                Suppliers AS supplier
                    FULL OUTER JOIN
                        PurchaseOrders AS purchaseOrder
                            ON supplier.SupplierId = purchaseOrder.SupplierId
            ORDER BY
                supplier.Name;
        """;

        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync(sql);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    // Create a purchase order header and its lines in one transaction
    public async Task<PurchaseOrder> CreateAsync
    (
        int supplierId,
        int warehouseId,
        List<(int ProductId, int Quantity, decimal UnitPrice)> purchaseOrderLines
    )
    {
        var order = new PurchaseOrder
        {
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            OrderDate = DateTime.UtcNow,
            Status = "Pending"
        };

        _context.PurchaseOrders.Add(order);
        await _context.SaveChangesAsync();

        foreach (var (productId, quantity, UnitPrice) in purchaseOrderLines)
        {
            var line = new PurchaseOrderLine
            {
                POId = order.POId,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = UnitPrice
            };
            _context.PurchaseOrderLines.Add(line);
        }
        
        await _context.SaveChangesAsync();
        return order;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateStatusAsync(int pOId, string newStatus)
    {
        var order = await _context.PurchaseOrders
            .FirstOrDefaultAsync(purchaseOrder => purchaseOrder.POId == pOId);

        if (order is null) return false;

        order.Status = newStatus;
        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int pOId)
    {
        var order = await _context.PurchaseOrders
            .Include(purchaseOrder => purchaseOrder.Lines)
            .FirstOrDefaultAsync(purchaseOrder => purchaseOrder.POId == pOId);
        
        if (order is null) return false;
        
        _context.PurchaseOrderLines.RemoveRange(order.Lines);
        _context.PurchaseOrders.Remove(order);
        await _context.SaveChangesAsync();
        
        return true;
    }
}