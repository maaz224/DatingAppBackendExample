using System.ComponentModel.DataAnnotations;

namespace DatingBackend.Dtos
{
    public class SendLikeRequest
    {
        [Required]
        public int LikerUserId { get; set; }

        [Required]
        public int LikedUserId { get; set; }
    }

    public class CreateMatchRequest
    {
        [Required]
        public int LikerUserId { get; set; }

        [Required]
        public int LikedUserId { get; set; }
    }

    public class UnmatchRequest
    {
        [Required]
        public int UserId1 { get; set; }

        [Required]
        public int UserId2 { get; set; }
    }
}