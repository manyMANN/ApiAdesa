using CRUDApi.DataContext;
using CRUDApi.Models;
using CRUDApi.Models.Dtos;
using CRUDApi.Repositorio.IRepositorio;

namespace CRUDApi.Repositorio
{
    public class SubmoduloRepositorio : ISubmoduloRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public SubmoduloRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;
        }
        public bool CreateSubmodulo(Submodulo submodulo)
        {
            _bd.Submodulos.Add(submodulo);
            return Save();
        }

        public bool DeleteSubmodulo(int id)
        {
            var submodulo = _bd.Submodulos.FirstOrDefault(m => m.Id == id);
            if (submodulo == null) return false;

            _bd.Submodulos.Remove(submodulo);
            return Save();
        }

        public bool DeleteSubmodulo(string label)
        {
            var submodulo = _bd.Submodulos.FirstOrDefault(m => m.Label == label);
            if (submodulo == null) return false;

            _bd.Submodulos.Remove(submodulo);
            return Save();
        }

        public bool DeleteSubmodulo(Submodulo submodulo)
        {
            _bd.Submodulos.Remove(submodulo);
            return Save();
        }

        public Submodulo GetSubmodulo(int id)
        {
            return _bd.Submodulos.FirstOrDefault(c => c.Id == id);
        }

        public Submodulo GetSubmodulo(string label)
        {
            return _bd.Submodulos.FirstOrDefault(c => c.Label == label);
        }

        public ICollection<Submodulo> GetSubmodulos()
        {
            return _bd.Submodulos.OrderBy(m => m.Label).ToList();
        }

        public bool Save()
        {
            return _bd.SaveChanges() >= 0;
        }

        public bool UpdateSubmodulo(Submodulo submodulo)
        {
            _bd.Submodulos.Update(submodulo);
            return Save();
        }
    }
}
