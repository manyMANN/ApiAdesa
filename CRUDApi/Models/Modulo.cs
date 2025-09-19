namespace CRUDApi.Models
{
    public class Modulo
    {
        public int Id { get; set; }
        public string Icon  { get; set; }
        public string Label { get; set; }
        public string Sublabel { get; set; }
        public string Route { get; set; }
        public ICollection<Submodulo> Submodulos { get; set; }

    }
}
