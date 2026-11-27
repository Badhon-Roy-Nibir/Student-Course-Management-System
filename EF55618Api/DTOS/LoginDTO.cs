using System.ComponentModel.DataAnnotations;

namespace EF55618Api.DTOS
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }

    }
}
