using CRUDApi.Models;
using CRUDApi.Models.Dtos;
using Microsoft.AspNetCore.Identity;

namespace CRUDApi.Repositorio.IRepositorio
{
    public interface IUsuarioRepositorio
    {
        ICollection<Usuario> GetUsuarios();
        Usuario GetUsuario(string Id);
        Usuario GetUsuarioNombre(string nombre);
        bool CreateUsuario(Usuario usuario);
        bool UpdateUsuario(Usuario usuario);
        bool DeleteUsuario(Usuario usuario);
        bool Save();
        Task<string> LoginAsync(UsuarioLoginDTO usuarioLoginDto);
        Task<IdentityResult> RegisterAsync(UsuarioRegisterDTO usuarioRegisterDto);
        Task<bool> ExistPuestoAsync(string puestoId);
    }
}
