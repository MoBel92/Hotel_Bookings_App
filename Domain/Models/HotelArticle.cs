using System.ComponentModel.DataAnnotations;
using StartMyNewApp.Domain.Interface;

namespace StartMyNewApp.Domain.Models
{
    public class HotelArticle : ISoftDeletable
    {
        public int HotelID { get; set; }

        [Required, MaxLength(255)]
        public string HotelName { get; set; } = string.Empty;

        [Required]
        public string HotelDescription { get; set; } = string.Empty;

        [Range(1, 5)]
        public int HotelStars { get; set; }

        [Required, MaxLength(255)]
        public string Street { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        // Stored as JSON via conversion in AppDbContext
        public List<string> ImagePaths { get; set; } = new();

        public string Policies { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

        // Owner (User)
        public int? OwnerId { get; set; }
        public virtual User? Owner { get; set; }

        // Navs
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
        public virtual ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();

        // Soft-delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
