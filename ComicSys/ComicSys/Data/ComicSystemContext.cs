using ComicSys.Models;
using Microsoft.EntityFrameworkCore;

namespace ComicSys.Data;

public class ComicSystemContext : DbContext
{
    public ComicSystemContext(DbContextOptions<ComicSystemContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ComicBook> ComicBooks => Set<ComicBook>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<RentalDetail> RentalDetails => Set<RentalDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rental>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RentalDetail>()
            .HasOne(d => d.Rental)
            .WithMany(r => r.RentalDetails)
            .HasForeignKey(d => d.RentalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RentalDetail>()
            .HasOne(d => d.ComicBook)
            .WithMany(b => b.RentalDetails)
            .HasForeignKey(d => d.ComicBookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
