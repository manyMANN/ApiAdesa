using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Pedido
    {
        [Key]
        public int PedidoId { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public ICollection<Orden> Ordenes { get; set; }
        public DateTime FechaS { get; set; }
        public DateTime FechaE { get; set; }
        public decimal Anticipo { get; set; }
        public decimal Total { get; set; }
        public int LogisticaId { get; set; }
        public Logistica Logistica { get; set; }
        public int EstatusId { get; set; }
        public EstatusPedido EstatusPedido { get; set; }
    }
}
