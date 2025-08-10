namespace StartMyNewApp.Domain.Models
{
    public class Wishlist
    {
        public int WishlistId { get; set; }

        // FKs
        public int UserId { get; set; }
        public int? HotelId { get; set; } // Nullable to make relationship optional

        public DateTime AddedDate { get; set; }
        public bool IsActive { get; set; }

        // Navs
        public virtual User User { get; set; } = null!;
        public virtual HotelArticle? HotelArticle { get; set; }
    }
}
