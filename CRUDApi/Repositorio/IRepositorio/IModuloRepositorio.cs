using CRUDApi.Models;
using CRUDApi.Models.Dtos;

namespace CRUDApi.Repositorio.IRepositorio
{
    public interface IModuloRepositorio
    {
        ICollection<Modulo> GetModulos();
        Modulo GetModulo(int id);
        Modulo GetModulo(string label);
        bool CreateModulo(Modulo modulo);
        bool UpdateModulo(Modulo modulo);
        bool DeleteModulo(Modulo modulo);
        bool DeleteModulo(int id);
        bool DeleteModulo(string id);
        bool Save();
    }
}
