namespace StartMyNewApp.Domain.Models
{
    public class Message
    {
        public int MessageId { get; set; }

        // FKs to the SAME principal (User)
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }

        public string MessageBody { get; set; } = string.Empty;
        public DateTime SentDate { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        // Navs
        public virtual User Sender { get; set; } = null!;
        public virtual User Receiver { get; set; } = null!;
    }
}

