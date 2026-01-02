using System.ComponentModel.DataAnnotations;

namespace TimeSheet.ServiceLayer.models.authentication
{
    public class LoginRequestDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }


}
