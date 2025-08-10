namespace StartMyNewApp.Domain.Models
{
    public class Amenity
    {
        public int AmenityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }

        // FK
        public int HotelId { get; set; }

        // Navs
        public virtual HotelArticle? HotelArticle { get; set; }
    }
}
