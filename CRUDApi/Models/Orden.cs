using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Orden
    {
        [Key]
        public int OrdenId { get; set; }
        public int ModeloId { get; set; }
        public Modelo Modelo { get; set;  }
        public int CorridaId { get; set; }
        public Corrida Corrida { get; set; }
        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; }
        public int NDocenas { get; set; }

    }
}
