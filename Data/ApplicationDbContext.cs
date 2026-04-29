using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QLPhongTro.Models.Entities;

namespace QLPhongTro.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<RentalContract> RentalContracts { get; set; }

        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var property in builder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }
            // -----------------------------

            builder.Entity<Room>()
                .HasOne(r => r.Owner)
                .WithMany(u => u.Rooms)
                .HasForeignKey(r => r.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RoomImage>()
                .HasOne(i => i.Room)
                .WithMany(r => r.RoomImages)
                .HasForeignKey(i => i.RoomID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Invoice>()
                .HasOne(i => i.Room)
                .WithMany(r => r.Invoices)
                .HasForeignKey(i => i.RoomID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RentalContract>()
                .HasOne(rc => rc.Room)
                .WithMany(r => r.RentalContracts)
                .HasForeignKey(rc => rc.RoomID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}