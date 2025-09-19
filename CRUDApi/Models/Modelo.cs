using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Modelo
    {
        [Key]
        public int ModeloId { get; set; }
        public string Nombre { get; set; }
        public string CPrimario { get; set; }
        public string CSecundario { get; set; }
        public string CForro { get; set; }
        public string CSuela { get; set; }
        public string CAgujeta { get; set; }
        public string Observaciones { get; set; }

        public ICollection<Orden> Ordenes { get; set; }
    }
}
