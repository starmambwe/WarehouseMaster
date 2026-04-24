using System.Collections;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WarehouseMaster.Data.DTOs;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data.Services;

public class ProductService(WarehouseMasterContext context, IConfiguration configuration)
{
    private readonly WarehouseMasterContext _context = context;
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string not found.");

    // ─── READ — EF Core ───────────────────────────────────────────────────

    // Get all products with Category and Supplier loaded - uses INNER JOIN internally
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(product => product.Category)
            .Include(product => product.Supplier)
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    // Get one Product by ID with related data loaded
    public async Task<Product?> GetByIdAsync(int productId)
    {
        return await _context.Products
            .Include(product => product.Category)
            .Include(product => product.Supplier)
            .FirstOrDefaultAsync(product => product.ProductId == productId);
    }

    // ─── READ — Dapper + Raw SQL ──────────────────────────────────────────

    // Get a flat product summary combining Products, Categories, Suppliers,
    // and total stock from Inventory — demonstrates INNER JOIN + LEFT JOIN
    public async Task<IEnumerable<ProductSummaryDto>> GetProductSummariesAsync()
    {
        const string sql = 
            """
                SELECT
                    product.ProductId,
                    product.Name AS ProductName,
                    category.Name AS CategoryName,
                    supplier.Name AS SupplierName,
                    product.UnitPrice,
                    product.ReorderLevel,
                    COALESCE(SUM(inventory.Quantity), 0) AS TotalStock
                FROM
                    Products AS product
                        INNER JOIN
                            Categories AS category ON product.CategoryId = category.CategoryId
                        INNER JOIN
                            Suppliers AS supplier ON product.SupplierId = supplier.SupplierId
                        LEFT JOIN
                            Inventory AS inventory ON product.ProductId = inventory.ProductId
                GROUP BY
                    product.ProductId,
                    product.Name,
                    category.Name,
                    supplier.Name,
                    product.UnitPrice,
                    product.ReorderLevel
                ORDER BY
                    product.Name
            """;
        
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<ProductSummaryDto>(sql);
    }

    // ─── CREATE ───────────────────────────────────────────────────────────

    public async Task<Product> CreateAsync(string name, string? description, int categoryId, int supplierId, decimal unitPrice, int reorderLevel)
    {
        var product = new Product
        {
            Name = name,
            Description = description,
            CategoryId = categoryId,
            SupplierId = supplierId,
            UnitPrice = unitPrice,
            ReorderLevel = reorderLevel
        };
        
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return product;
    }

    // ─── UPDATE ───────────────────────────────────────────────────────────

    public async Task<bool> UpdateAsync(int productId, string newName, string? newDescription, int newCategoryId, int newSupplierId, decimal newUnitPrice, int newReorderLevel)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(product => product.ProductId == productId);

        if (product is null) return false;

        product.Name = newName;
        product.Description = newDescription;
        product.CategoryId = newCategoryId;
        product.SupplierId = newSupplierId;
        product.UnitPrice = newUnitPrice;
        product.ReorderLevel = newReorderLevel;

        await _context.SaveChangesAsync();

        return true;
    }

    // ─── DELETE ───────────────────────────────────────────────────────────

    public async Task<bool> DeleteAsync(int productId)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(product => product.ProductId == productId);

        if (product is null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }
}