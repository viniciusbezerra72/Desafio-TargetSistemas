using Microsoft.EntityFrameworkCore;
using Stock.Domain.Abstractions;
using Stock.Domain.Entities;

namespace Stock.Infrastructure;

public class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>(e =>
        {
            e.HasKey(x => x.ProductCode);
            e.Property(x => x.ProductCode).ValueGeneratedNever();
            e.Property(x => x.ProductDescription).IsRequired().HasMaxLength(200);
            e.ToTable("Products");

            e.OwnsMany(x => x.Units, u =>
            {
                u.WithOwner().HasForeignKey("ProductCode");
                u.Property<int>("Id").ValueGeneratedOnAdd();
                u.HasKey("Id");

                u.Property(x => x.Code).HasMaxLength(10).IsRequired();
                u.Property(x => x.Factor).IsRequired();
                u.ToTable("Units");
            });
        });

        b.Entity<Movement>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Description).HasMaxLength(200).IsRequired();
            e.Property(x => x.Date).HasColumnType("datetime2");
            e.HasIndex(x => x.ProductCode);
            e.ToTable("Movements");
        });
    }
}
