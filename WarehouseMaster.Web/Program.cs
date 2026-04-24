using Microsoft.EntityFrameworkCore;
using WarehouseMaster.Data;
using WarehouseMaster.Data.Services;
using WarehouseMaster.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// ─── Services ────────────────────────────────────────────────────────────────

// Register Razor components with interactive server rendering
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register the DbContext with EF Core, pointing it at SQL Server
// The connection string is read from appsettings.json
builder.Services.AddDbContext<WarehouseMasterContext>
(options =>
    options.UseSqlServer
    (
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ─── Application Services ─────────────────────────────────────────────────

// Register the CategoryService
builder.Services.AddScoped<CategoryService>();

// Register the SupplierService
builder.Services.AddScoped<SupplierService>();

// Register the WarehouseService
builder.Services.AddScoped<WarehouseService>();

// Register the CustomerService
builder.Services.AddScoped<CustomerService>();

// Register the ProductService
builder.Services.AddScoped<ProductService>();

// Register the InventoryService
builder.Services.AddScoped<InventoryService>();

// Register the PurchaseOrderService
builder.Services.AddScoped<PurchaseOrderService>();

// Register the SalesOrderService
builder.Services.AddScoped<SalesOrderService>();

// Register the LocationService
builder.Services.AddScoped<LocationService>();

// ─── Pipeline ────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();