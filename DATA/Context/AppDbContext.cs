using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using StartMyNewApp.Domain.Models;
using StartMyNewApp.Domain.Interface;
using System.Linq.Expressions;
using System.Text.Json;

namespace DATA.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<HotelArticle> HotelArticles { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Global soft-delete filter
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var clr = entityType.ClrType;
                if (typeof(ISoftDeletable).IsAssignableFrom(clr))
                {
                    var param = Expression.Parameter(clr, "e");
                    var isDeletedProp = Expression.Property(param, nameof(ISoftDeletable.IsDeleted));
                    var body = Expression.Equal(isDeletedProp, Expression.Constant(false));
                    var lambda = Expression.Lambda(body, param);
                    modelBuilder.Entity(clr).HasQueryFilter(lambda);
                }
            }

            // ---- Create ValueComparer OUTSIDE of expression tree
            var stringListComparer = new ValueComparer<List<string>>(
                (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                c => (c ?? new List<string>()).Aggregate(0, (a, v) => HashCode.Combine(a, v != null ? v.GetHashCode() : 0)),
                c => c == null ? new List<string>() : new List<string>(c)
            );

            // ---- Store ImagePaths as JSON
            modelBuilder.Entity<HotelArticle>()
                .Property(h => h.ImagePaths)
                .HasConversion(
                    v => JsonSerializer.Serialize(v ?? new List<string>(), (JsonSerializerOptions?)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .Metadata.SetValueComparer(stringListComparer);

            // ---- Keys
            modelBuilder.Entity<HotelArticle>().HasKey(h => h.HotelID);
            modelBuilder.Entity<Comment>().HasKey(c => c.IdComment);
            modelBuilder.Entity<User>().HasKey(u => u.IdUser);
            modelBuilder.Entity<Location>().HasKey(l => l.IdLocation);
            modelBuilder.Entity<Booking>().HasKey(b => b.IdBooking);
            modelBuilder.Entity<Room>().HasKey(r => r.RoomId);
            modelBuilder.Entity<Payment>().HasKey(p => p.PaymentId);
            modelBuilder.Entity<Wishlist>().HasKey(w => w.WishlistId);
            modelBuilder.Entity<Amenity>().HasKey(a => a.AmenityId);
            modelBuilder.Entity<Message>().HasKey(m => m.MessageId);
            modelBuilder.Entity<Notification>().HasKey(n => n.NotificationId);

            // ---- Relationships
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.HotelArticle)
                .WithMany(h => h.Comments)
                .HasForeignKey(c => c.HotelID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.HotelArticle)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Message Sender/Receiver
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- Decimal precision
            modelBuilder.Entity<Payment>()
                .Property(p => p.TotalAmount)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Room>()
                .Property(r => r.Price)
                .HasColumnType("decimal(18, 2)");

            // ---- Indexes
            modelBuilder.Entity<Booking>().HasIndex(b => b.UserId);
            modelBuilder.Entity<Comment>().HasIndex(c => c.UserId);
        }
    }
}
