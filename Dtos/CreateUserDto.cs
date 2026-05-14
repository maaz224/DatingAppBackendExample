using System.ComponentModel.DataAnnotations;

namespace DatingBackend.DTOs
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "First Name is Required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        public bool Verified { get; set; }

        [Required(ErrorMessage = "User Name is Required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Age is Required")]
        public double Age { get; set; }

        [Required(ErrorMessage = "Bio is Required")]
        public string Bio { get; set; }

        [Required(ErrorMessage = "Interest is required")]
        public string interest { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }
}