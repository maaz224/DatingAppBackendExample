using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DatingBackend.Models
{
    public class Messages
    {
        [Key]
        public int Id { get; set; }

        public int SenderId { get; set; }
        public int ReceiverId { get; set; }  // ← This is crucial!
        public int MatchId { get; set; }
        public string MessageContent { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        // Navigation properties
        
        [ForeignKey("SenderId")]
        public virtual Users? Sender { get; set; }
        [ForeignKey("ReceiverId")]
        public virtual Users? Receiver { get; set; }
        [ForeignKey("MatchId")]
        public virtual Match? Match { get; set; }
    }

    public class SendMessageDto
    {
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }  // ← Explicit receiver
        public int MatchId { get; set; }
        public string MessageContent { get; set; }
    }
}