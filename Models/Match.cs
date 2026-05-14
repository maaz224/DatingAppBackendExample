using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatingBackend.Models
{
    public class Match
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("User1")]
        public int User1Id { get; set; }
        [ForeignKey("User2")]
        public int User2Id { get; set; }
      
        public DateTime MatchedAt { get; set; }
        // Navigation properties (optional but recommended)
        public virtual Users? User1 { get; set; }
        public virtual Users? User2 { get; set; }
        public virtual ICollection<Messages> Messages { get; set; } = new List<Messages>();

    }
    public class UserLike
    {
        [Key]
        public int Id { get; set; }  // Add separate primary key
        [ForeignKey("LikerUser")]
        public int LikerUserId { get; set; }
        [ForeignKey("LikedUser")]
        public int LikedUserId { get; set; }
        public DateTime LikedAt { get; set; }
        public virtual Users LikerUser { get; set; }
        public virtual Users LikedUser { get; set; }
    }
}
