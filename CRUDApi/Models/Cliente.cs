using System.ComponentModel.DataAnnotations;

namespace CRUDApi.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public decimal Adeudo { get; set; }
        public int NumeroPedidos { get; set; }
    }
}
