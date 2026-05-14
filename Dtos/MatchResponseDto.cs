using System.ComponentModel.DataAnnotations;

namespace DatingBackend.DTOs
{
    public class MatchResponseDto
    {
        public int Id { get; set; }

        [Required]
        public int User1Id { get; set; }

        [Required]
        public int User2Id { get; set; }

        [Required]
        public DateTime MatchedAt { get; set; }

        public string OtherUserName { get; set; }
        public string OtherUserImage { get; set; }
        public int OtherUserId { get; set; }
        public int OtherUserAge { get; set; }
        public string OtherUserBio { get; set; }

        public string LastMessage { get; set; }
        public DateTime? LastMessageTime { get; set; }
        public int UnreadMessageCount { get; set; }
    }
}