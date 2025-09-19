using System.ComponentModel.DataAnnotations.Schema;

namespace CRUDApi.Models.Dtos
{
    public class SubmoduloRegisterDTO
    {
        public string Icon { get; set; }
        public string Label { get; set; }
        public string Sublabel { get; set; }
        public string Route { get; set; }
        public int ModuloId { get; set; }
    }
}
