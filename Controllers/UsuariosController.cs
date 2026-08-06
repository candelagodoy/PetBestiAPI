using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetBestiAPI.Models;
using PetBestiAPI.Services;
using PetBestiAPI.DTOs.Request;
using PetBestiAPI.DTOs.Response;


namespace PetBestiAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly IConfiguration _configuration;
        private readonly TokenService _tokenService;
        private readonly PasswordService _passwordService;
        public UsuariosController(DataContext context, TokenService tokenService, PasswordService passwordService, IConfiguration configuration)
        {
            _context = context;
            _tokenService = tokenService;
            _passwordService = passwordService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        //[AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UsuarioRequest request)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null || !_passwordService.VerifyPassword(request.Clave, usuario.Clave))
            {
                return Unauthorized(new { message = "Usuario y/o contraseña incorrectos" });
            }

            string token = _tokenService.GenerarToken(_configuration, usuario);
            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Usuario usuario)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email))
            {
                return BadRequest(new { message = "El correo electrónico ya está registrado." });
            }

            usuario.Clave = _passwordService.HashPassword(usuario.Clave);
            usuario.FechaRegistro = DateTime.Now;
            usuario.Estado = true;
            usuario.IdRol = 1;

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario registrado exitosamente." });
        }
    }
}