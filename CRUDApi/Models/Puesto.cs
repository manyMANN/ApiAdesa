using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Puesto
    {
        [Key]
        public string PuestoId { get; set; }
        public string Nombre { get; set; }  
        public ICollection<Usuario> Usuarios { get; set; }
    }
}
