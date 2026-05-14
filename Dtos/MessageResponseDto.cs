using System.ComponentModel.DataAnnotations;

namespace DatingBackend.DTOs
{
    public class MessageResponseDto
    {
        public int Id { get; set; }

        [Required]
        public int SenderId { get; set; }

        [Required]
        public int ReceiverId { get; set; }

        [Required]
        public int MatchId { get; set; }

        [Required]
        public string MessageContent { get; set; }

        [Required]
        public DateTime SentAt { get; set; }

        [Required]
        public bool IsRead { get; set; }

        // Display info - no circular references!
        public string SenderName { get; set; }
        public string SenderImage { get; set; }
        public string ReceiverName { get; set; }

        // Optional: Useful for UI styling
        public bool IsFromCurrentUser { get; set; }
    }
}