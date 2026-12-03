using Domain.Household;
using Domain.MasterData;
using Domain.ShoppingList;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Context;

public class ConfigDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly ILogger<ConfigDbContext> _logger;
    
    public DbSet<Household> Households { get; set; }
    public DbSet<HouseholdMembership> HouseholdMemberships { get; set; }
    public DbSet<Grocery> Groceries { get; set; }
    public DbSet<GroceryList> GroceryLists { get; set; }
    public DbSet<ListItem> ListItems { get; set; }
    public DbSet<Measurement> Measurements { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Store> Stores { get; set; }
    
    public ConfigDbContext(ILogger<ConfigDbContext> logger, DbContextOptions<ConfigDbContext> options) : base(options)
    {
        _logger = logger;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HouseholdMembership>(entity =>
        {
            entity.HasKey(m => new { m.HouseholdId, m.UserId });

            entity.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Household>(entity =>
        {
            entity.HasMany(h => h.Memberships)
                .WithOne()
                .HasForeignKey(h => h.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(h => h.Groceries)
                .WithOne()
                .HasForeignKey(h => h.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasMany(h => h.GroceryLists)
                .WithOne()
                .HasForeignKey(h => h.HouseholdId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GroceryList>(entity =>
        {
            entity.HasMany(g => g.ListItems)
                .WithOne()
                .HasForeignKey(l => l.GroceryListId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<ListItem>(entity =>
        {
            entity.HasOne(l => l.Grocery)
                .WithMany()
                .HasForeignKey(l => l.GroceryId)
                .OnDelete(DeleteBehavior.NoAction);
            
            entity.HasOne(l => l.Product)
                .WithMany()
                .HasForeignKey(l => l.ProductId)
                .OnDelete(DeleteBehavior.NoAction);
            
            entity.HasOne(l => l.ItemStore)
                .WithMany()
                .HasForeignKey(l => l.StoreId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Grocery>(entity =>
        {
            entity.HasMany(g => g.Products)
                .WithOne()
                .HasForeignKey(g => g.GroceryId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasOne(p => p.Measurement)
                .WithMany()
                .HasForeignKey(p => p.MeasurementId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}