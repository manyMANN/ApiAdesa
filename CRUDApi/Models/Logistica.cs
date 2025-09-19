using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Logistica
    {
        [Key]
        public int LogisticaId { get; set; }
        public string LogisticaN { get; set; }
        public string Referencia { get; set; }
        public ICollection<Pedido> Pedidos { get; set; }
    }
}
