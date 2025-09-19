using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models.Dtos
{
    public class UsuarioUpdateDTO
    {
        [Required]
        public string Email { get; set; }
        public string Nombre { get; set; }
        public string PuestoId { get; set; }
    }
}
