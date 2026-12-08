using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data;

public class SalesContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Store> Stores { get; set; }
    public DbSet<Sale> Sales { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // غيّر Server حسب جهازك، مثلا .\SQLEXPRESS أو (localdb)\MSSQLLocalDB
        optionsBuilder.UseSqlServer(
            "Server=.;Database=SalesDatabase;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(50).IsUnicode();
            entity.Property(p => p.Price).HasPrecision(18, 2);

            // STEP 2: شيل الكومنت من الـ 3 سطور الجايين
            // entity.Property(p => p.Description)
            //     .HasMaxLength(250)
            //     .HasDefaultValue("No description");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(100).IsUnicode();
            entity.Property(c => c.Email).HasMaxLength(80).IsUnicode(false);
        });

        modelBuilder.Entity<Store>()
            .Property(s => s.Name).HasMaxLength(80).IsUnicode();

        // STEP 3: شيل الكومنت من السطرين الجايين
        // modelBuilder.Entity<Sale>()
        //     .Property(s => s.Date).HasDefaultValueSql("GETDATE()");
    }
}
