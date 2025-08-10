namespace StartMyNewApp.Domain.Models
{
    public class Booking
    {
        public int IdBooking { get; set; }

        // FKs
        public int UserId { get; set; }
        public int HotelID { get; set; }
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        // Navs
        public virtual User? User { get; set; }
        public virtual HotelArticle? HotelArticle { get; set; }
        public virtual Room? Room { get; set; }

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
