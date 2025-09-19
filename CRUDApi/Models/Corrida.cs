using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Corrida
    {
        [Key]
        public int CorridaId { get; set; }
        public string Nombre { get; set; }
        public int Talla1 { get; set; }
        public int Talla2 { get; set; }
        public int Talla3 { get; set; }

        public ICollection<Orden> Ordenes { get; set; }
    }
}
