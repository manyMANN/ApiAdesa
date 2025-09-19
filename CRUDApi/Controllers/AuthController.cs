using CRUDApi.Models.Dtos;
using CRUDApi.Repositorio.IRepositorio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUDApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepo;

        public AuthController(IUsuarioRepositorio usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UsuarioRegisterDTO usuarioRegister)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var resulado = await _usuarioRepo.RegisterAsync(usuarioRegister);

            if (!resulado.Succeeded)
            {
                return BadRequest(resulado.Errors);
            }

            return Ok("Usuario registrado correctamente");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO usuarioLogin)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = await _usuarioRepo.LoginAsync(usuarioLogin);

            if(token == null)
            {
                return Unauthorized("Usuario o contraseña incorrectos");
            }

            return Ok(new { token });
        }
    }
}
