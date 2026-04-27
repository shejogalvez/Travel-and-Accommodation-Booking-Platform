using System.ComponentModel.DataAnnotations;
namespace Backend.Dto
{
    public class LoginDto
    {
        public string Username { get; set; } = null!;
        
        public string Password { get; set; } = null!;
    }
}