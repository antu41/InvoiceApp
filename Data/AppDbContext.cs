using InvoiceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p => p.Id);
                e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Customer>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Email).HasMaxLength(100);
            });

            modelBuilder.Entity<Invoice>(e =>
            {
                e.HasKey(i => i.Id);
                e.Property(i => i.Total).HasColumnType("decimal(18,2)");
                e.Property(i => i.InvoiceDate).HasDefaultValueSql("GETDATE()");
                e.HasOne<Customer>()
                 .WithMany()
                 .HasForeignKey(i => i.CustomerId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<InvoiceItem>(e =>
            {
                e.HasKey(ii => ii.Id);
                e.Property(ii => ii.Price).HasColumnType("decimal(18,2)");
                e.HasOne<Invoice>()
                 .WithMany(i => i.Items)
                 .HasForeignKey(ii => ii.InvoiceId);
                e.HasOne<Product>()
                 .WithMany()
                 .HasForeignKey(ii => ii.ProductId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}