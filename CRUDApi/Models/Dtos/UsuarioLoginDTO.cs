using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models.Dtos
{
    public class UsuarioLoginDTO
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
