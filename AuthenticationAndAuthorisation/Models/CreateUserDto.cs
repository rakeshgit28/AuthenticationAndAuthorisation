namespace AuthenticationAndAuthorisation.Models
{
    public class CreateUserDto
    {
        //public string FullName { get; set; }
        //public string Email { get; set; }
        //public string Password { get; set; }  
        //public string Role { get; set; }



        public int UserId { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string? Role { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
