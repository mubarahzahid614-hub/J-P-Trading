using JPTrading.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace JPTrading.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<SheetNote> SheetNotes => Set<SheetNote>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<BankInfo> BankInfos => Set<BankInfo>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();

        b.Entity<Vehicle>()
            .HasMany(v => v.Notes).WithOne()
            .HasForeignKey(n => n.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Order>()
            .HasOne(o => o.Vehicle).WithMany()
            .HasForeignKey(o => o.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}