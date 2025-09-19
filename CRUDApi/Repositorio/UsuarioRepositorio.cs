using CRUDApi.DataContext;
using CRUDApi.Models;
using CRUDApi.Models.Dtos;
using CRUDApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CRUDApi.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ApplicationDbContext _bd;
        private readonly UserManager<Usuario> _userManager;
        private readonly IConfiguration _configuration;

        //Constructor
        public UsuarioRepositorio(ApplicationDbContext bd, UserManager<Usuario> userManager, IConfiguration configuration)
        {
            _bd = bd;
            _userManager = userManager;
            _configuration = configuration;
        }
        public bool CreateUsuario(Usuario usuario)
        {
            _bd.Usuarios.Add(usuario);
            return Save();
        }

        public bool DeleteUsuario(Usuario usuario)
        {
            _bd.Usuarios.Remove(usuario);
            return Save();
        }

        public Usuario GetUsuario(string usuarioId)
        {
            return _bd.Usuarios.FirstOrDefault(c => c.Id == usuarioId);
        }

        public Usuario GetUsuarioNombre(string nombre)
        {
            return _bd.Usuarios.FirstOrDefault(c => c.Nombre == nombre);
        }

        public ICollection<Usuario> GetUsuarios()
        {
            return _bd.Usuarios.OrderBy(c => c.Id).ToList();
        }

        public bool Save()
        {
            return _bd.SaveChanges() >= 0;
        }

        public bool UpdateUsuario(Usuario usuario)
        {
            _bd.Usuarios.Update(usuario);
            return Save();
        }

        public async Task<string> LoginAsync(UsuarioLoginDTO usuarioLoginDto)
        {
            var user = await _userManager.FindByEmailAsync(usuarioLoginDto.Email);
            if(user == null)
            {
                return null;
            }

            var isValid = await _userManager.CheckPasswordAsync(user, usuarioLoginDto.Password);
            if (!isValid)
            {
                return null;
            }
            return GenerateJwtToken(user);
        }

        public async Task<IdentityResult> RegisterAsync(UsuarioRegisterDTO usuarioRegisterDto)
        {
            var usuario = new Usuario
            {
                UserName = usuarioRegisterDto.Email,
                Email = usuarioRegisterDto.Email,
                Nombre = usuarioRegisterDto.Nombre,
                PuestoId = usuarioRegisterDto.PuestoId
            };

            // Identity crea el usuario y encripta automáticamente la contraseña
            var resultado = await _userManager.CreateAsync(usuario, usuarioRegisterDto.Password);
            return resultado;
        }

        public async Task<bool> ExistPuestoAsync(string puestoId)
        {
            return await _bd.Puestos.AnyAsync(p => p.PuestoId == puestoId);
        }
    
        private string GenerateJwtToken(IdentityUser user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
