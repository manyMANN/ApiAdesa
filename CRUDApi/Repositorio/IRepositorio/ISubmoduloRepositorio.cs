using CRUDApi.Models;
using CRUDApi.Models.Dtos;

namespace CRUDApi.Repositorio.IRepositorio
{
    public interface ISubmoduloRepositorio
    {
        ICollection<Submodulo> GetSubmodulos();
        Submodulo GetSubmodulo(int id);
        Submodulo GetSubmodulo(string label);
        bool CreateSubmodulo(Submodulo submodulo);
        bool UpdateSubmodulo(Submodulo submodulo);
        bool DeleteSubmodulo(int id);
        bool DeleteSubmodulo(string label);
        bool DeleteSubmodulo(Submodulo submodulo);
        bool Save();
    }
}
