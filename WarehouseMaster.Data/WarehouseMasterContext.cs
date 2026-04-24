using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data.Entities;

namespace WarehouseMaster.Data;

public class WarehouseMasterContext(DbContextOptions<WarehouseMasterContext> options) : DbContext(options)
{

    // One DbSet per table - these are what you query against in C#
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Inventory> Inventories { get; set; } = null!;
    public DbSet<Location> Locations { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; } = null!;
    public DbSet<PurchaseOrderLine> PurchaseOrderLines { get; set; } = null!;
    public DbSet<SalesOrder> SalesOrders { get; set; } = null!;
    public DbSet<SalesOrderLine> SalesOrderLines { get; set; } = null!;
    public DbSet<StockTransaction> StockTransactions { get; set; } = null!;
    public DbSet<Supplier> Suppliers { get; set; } = null!;
    public DbSet<Warehouse> Warehouses { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Decimal precision and scale - matches SQL Server schema (18, 2)
        modelBuilder.Entity<Product>()
            .Property(p => p.UnitPrice)
            .HasPrecision(18, 2);
        
        modelBuilder.Entity<PurchaseOrderLine>()
            .Property(pol => pol.UnitPrice)
            .HasPrecision(18, 2);
        
        modelBuilder.Entity<SalesOrderLine>()
            .Property(sol => sol.UnitPrice)
            .HasPrecision(18, 2);
        
        // PurchaseOrder - primary key is POId, not PurchaseOrderId
        modelBuilder.Entity<PurchaseOrder>()
            .HasKey(po => po.POId);
        
        // PurchaseOrderLine - primary key is POLineId, not PurchaseOrderLineId
        modelBuilder.Entity<PurchaseOrderLine>()
            .HasKey(pol => pol.POLineId);

        // SalesOrder - primary key is SOId, not SalesOrderId
        modelBuilder.Entity<SalesOrder>()
            .HasKey(so => so.SOId);
        
        // SalesOrderLine - primary key is SOLineId, not SalesOrderLineId
        modelBuilder.Entity<SalesOrderLine>()
            .HasKey(sol => sol.SOLineId);

        // StockTransaction - primary key is TransactionId, not StockTransactionId
        modelBuilder.Entity<StockTransaction>()
            .HasKey(st => st.TransactionId);

        // Location self-referencing relationship:
        // Tell EF Core explicitly how the parent-child relationship works
        modelBuilder.Entity<Location>()
            .HasOne(l => l.ParentLocation)
            .WithMany(l => l.ChildLocations)
            .HasForeignKey(l => l.ParentLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        // StockTransaction - ReferenceId is not a traditional FK.
        // So we tell EF Core not to treat it like one
        modelBuilder.Entity<StockTransaction>()
            .Property(st => st.ReferenceId)
            .IsRequired();
    }
}