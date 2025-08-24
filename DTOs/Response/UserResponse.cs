using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Response.UserResponseDto
{
    public class UserResponseDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Token { get; set; }
    }
}
