namespace DatingBackend.Dtos
{
   public partial class UserForLoginConfirmationDto
    {
        public byte[] PasswordHash { get; set; } = new byte [0]; //basically if its a null value set it as a array of 0 index or an empty []
        public byte[] PasswordSalt { get; set; } = new byte [0];
    }
}
