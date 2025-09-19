using CRUDApi.DataContext;
using CRUDApi.Models;
using CRUDApi.Repositorio.IRepositorio;

namespace CRUDApi.Repositorio
{
    public class ModuloRepositorio : IModuloRepositorio
    {
        private readonly ApplicationDbContext _bd;

        public ModuloRepositorio(ApplicationDbContext bd)
        {
            _bd = bd;     
        }

        public bool CreateModulo(Modulo modulo)
        {
            _bd.Modulos.Add(modulo);
            return Save();
        }

        public bool DeleteModulo(Modulo modulo)
        {
            _bd.Modulos.Remove(modulo);
            return Save();
        }

        public bool DeleteModulo(int id)
        {
            var modulo = _bd.Modulos.FirstOrDefault(m => m.Id == id);
            if (modulo == null) return false;

            _bd.Modulos.Remove(modulo);
            return Save();
        }

        public bool DeleteModulo(string label)
        {
            var modulo = _bd.Modulos.FirstOrDefault(m => m.Label == label);
            if (modulo == null) return false;

            _bd.Modulos.Remove(modulo);
            return Save();
        }

        public Modulo GetModulo(int id)
        {
            return _bd.Modulos.FirstOrDefault(mod => mod.Id == id);
        }

        public Modulo GetModulo(string label)
        {
            return _bd.Modulos.FirstOrDefault(mod => mod.Label == label);
        }

        public ICollection<Modulo> GetModulos()
        {
            return _bd.Modulos.OrderBy(c => c.Label).ToList();
        }

        public bool Save()
        {
            return _bd.SaveChanges() >= 0;
        }

        public bool UpdateModulo(Modulo modulo)
        {
            _bd.Modulos.Update(modulo);
            return Save();
        }
    }
}
