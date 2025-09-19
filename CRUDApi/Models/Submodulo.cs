using System.ComponentModel.DataAnnotations.Schema;

namespace CRUDApi.Models
{
    public class Submodulo
    {
        public int Id { get; set; }
        public string Icon { get; set; }
        public string Label { get; set; }
        public string Sublabel { get; set; }
        public string Route { get; set; }

        [ForeignKey("Modulo")]
        public int ModuloId { get; set; }
        public Modulo Modulo { get; set; }
    }
}
