namespace StartMyNewApp.Domain.Models
{
    public class Comment
    {
        public int IdComment { get; set; }
        public string Body { get; set; } = string.Empty;

        // FKs
        public int? HotelID { get; set; } // made nullable
        public int UserId { get; set; }

        public int Rating { get; set; }
        public string AdminReply { get; set; } = string.Empty;

        // Navs
        public virtual HotelArticle? HotelArticle { get; set; }
        public virtual User? User { get; set; }
    }
}
