using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace DatingBackend.Models
{
    public class Users
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First Name is Required ")]
        public  string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is Required ")]
        public  string LastName { get; set; }

        [Required(ErrorMessage = "Email is Required ")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public  string Email { get; set; }

        [Required(ErrorMessage = "Password  is Required ")]
        public   string Password { get; set; }
     
        public bool Verified { get; set; }

        [Required(ErrorMessage = "User Name is Required ")]
        public  string  UserName { get; set; }

        [Required(ErrorMessage = "Age is Required")]
     
        public double Age { get; set; }

        [Required(ErrorMessage = "Age is Required")]
        public  string Bio { get; set; }

        [Required(ErrorMessage = "Interest is required")]
        public  string interest { get; set; }
        //we need to map this to a GPS api which is going to get the coordinates for us and put them here basically, and our people who are going to be part of the search will be able to find it overhere I think. 
        public double Latitude { get; set; } //To do we need to figure out how to calculate latitude and longitude so we need a method for this . 
        public double Longitude { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public virtual ICollection<UserLike> LikesGiven { get; set; }
        public virtual ICollection<UserLike> LikesReceived { get; set; }
        public virtual ICollection<Match> MatchesAsUser1 { get; set; }
        public virtual ICollection<Match> MatchesAsUser2 { get; set; }
        public virtual ICollection<Messages> SentMessages { get; set; }
        public virtual ICollection<Messages> ReceivedMessages { get; set; }
    }
    public class AppUser : IdentityUser<int>
    {
        public int UserProfileId { get; set; }
        public virtual Users UserProfile { get; set; }
    }
    /*    public class Location
        {
            public double latitude { get; set; }
            public double longitude { get; set; }
        }

        public class Photos
        {
            public int id { get; set; }


            public string ImagePath { get; set; }
        }*/
}
