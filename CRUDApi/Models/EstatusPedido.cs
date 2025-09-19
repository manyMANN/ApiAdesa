using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class EstatusPedido
    {
        [Key]
        public int EstatusPedidoId { get; set; }
        public string Estatus { get; set; }
        public string Color { get; set; }
        public ICollection<Pedido> Pedidos { get; set; }
    }
}
