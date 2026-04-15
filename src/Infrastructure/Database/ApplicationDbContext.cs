using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

/// <summary>
/// EF Core database context configured for PostgreSQL with lowercase naming convention.
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Category ---
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PublicId)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(2000);

            entity.HasIndex(e => e.PublicId)
                .IsUnique();

            entity.HasIndex(e => e.Name)
                .IsUnique();
        });

        // --- Product ---
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PublicId)
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(2000);

            entity.Property(e => e.Sku)
                .HasMaxLength(50);

            entity.Property(e => e.Currency)
                .IsRequired()
                .HasMaxLength(3);

            entity.HasIndex(e => e.PublicId)
                .IsUnique();

            entity.HasIndex(e => e.Sku)
                .IsUnique()
                .HasFilter("sku IS NOT NULL");

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed a default category for quick-start convenience.
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                PublicId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"),
                Name = "General",
                Description = "Default product category",
                CreatedAtUtc = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            });
    }
}
