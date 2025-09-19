using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models.Dtos
{
    public class UsuarioRegisterDTO
    {
        [Required]
        public string Email { get; set; }

        [Required]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        public string Password { get; set; }

        public string Nombre { get; set; }
        public string PuestoId { get; set; }
    }
}
