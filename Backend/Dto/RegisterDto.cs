using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Backend.Dto
{
    public class RegisterDto
    {
        public string Username { get; set; } = null!;

        public string Email { get; set; } = null!;
        
        public string Password { get; set; } = null!;
    }
}