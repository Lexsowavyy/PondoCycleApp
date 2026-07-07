using Microsoft.EntityFrameworkCore;
using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class PondoCycleDbContext : DbContext
{
    public PondoCycleDbContext(DbContextOptions<PondoCycleDbContext> options) : base(options) { }

    public DbSet<Handler> Handlers => Set<Handler>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Cycle> Cycles => Set<Cycle>();
    public DbSet<Contribution> Contributions => Set<Contribution>();
    public DbSet<PublicGroup> PublicGroups => Set<PublicGroup>();
    public DbSet<CustomerPayment> CustomerPayments => Set<CustomerPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Handler>(e =>
        {
            e.HasKey(h => h.Id);
            e.Property(h => h.Id).HasMaxLength(50);
            e.Property(h => h.FullName).HasMaxLength(200).IsRequired();
            e.Property(h => h.Phone).HasMaxLength(20);
            e.Property(h => h.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(h => h.Email).IsUnique();
            e.Property(h => h.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Member>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Id).HasMaxLength(50);
            e.Property(m => m.FullName).HasMaxLength(200).IsRequired();
            e.Property(m => m.Phone).HasMaxLength(20);
            e.Property(m => m.Email).HasMaxLength(200).IsRequired();
            e.HasIndex(m => m.Email).IsUnique();
            e.Property(m => m.PasswordHash).IsRequired();
        });
    }
}
