namespace CRUDApi.Models.Dtos
{
    public class SubmoduloGetDTO
    {
        public int Id { get; set; }
        public string Icon { get; set; }
        public string Label { get; set; }
        public string Sublabel { get; set; }
        public string Route { get; set; }
        public int ModuloId { get; set; }
    }
}
