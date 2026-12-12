using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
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
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UsuarioRequest request)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null || !_passwordService.VerifyPassword(request.Clave, usuario.Clave))
            {
                return Unauthorized(new { message = "Usuario y/o contraseña incorrectos" });
            }

            string token = _tokenService.GenerarToken(_configuration, usuario);

            // datos básicos del usuario junto con el token
            var response = new UsuarioResponse
            {
                Token = token,
                IdUsuario = usuario.IdUsuario.ToString(),
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Rol = usuario.Rol?.TipoRol,
                SobreMi = usuario.SobreMi
            };

            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "El correo electrónico ya está registrado." });
            }

            var usuario = new Usuario
            {
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Direccion = request.Direccion,
                Telefono = request.Telefono,
                Email = request.Email,
                Clave = _passwordService.HashPassword(request.Clave),
                SobreMi = request.SobreMi ?? string.Empty,
                FechaRegistro = DateTime.Now,
                Estado = true,
                IdRol = 1 // 1 = "registrado" (estado inicial)
            };

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario registrado exitosamente." });
        }

        [HttpGet("perfil")]
        [Authorize]
        public async Task<ActionResult<Usuario>> Get()
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await _context.Usuarios
                    .Include(x => x.Rol)
                    .SingleOrDefaultAsync(x => x.Email == emailToken);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                usuario.Clave = null; // No retornar el hash de la clave
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("actualizar")]
        [Authorize]
        public async Task<IActionResult> Actualizar([FromBody] Usuario usuario)
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuarioO = await _context.Usuarios
                    .Include(x => x.Rol)
                    .FirstOrDefaultAsync(x => x.Email == emailToken);

                if (usuarioO == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                if (usuario.Email != usuarioO.Email && await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email && u.IdUsuario != usuarioO.IdUsuario))
                {
                    return BadRequest("El correo electrónico ya está en uso.");
                }

                usuario.Clave = usuarioO.Clave; // La contraseña solo se puede modificar desde cambiar contraseña
                usuario.IdUsuario = usuarioO.IdUsuario; // Conserva el ID original
                usuario.FechaRegistro = usuarioO.FechaRegistro; // Conserva la fecha de registro original
                usuario.IdRol = usuarioO.IdRol; // Conserva el rol original
                usuario.Estado = usuarioO.Estado; // Conserva el estado original
                usuario.SobreMi ??= usuarioO.SobreMi ?? string.Empty; // Conserva SobreMi si no se envía
                usuario.Direccion ??= usuarioO.Direccion ?? string.Empty; // Conserva Direccion si no se envía
                usuario.Telefono ??= usuarioO.Telefono ?? string.Empty; // Conserva Telefono si no se envía

                _context.Entry(usuarioO).CurrentValues.SetValues(usuario); // copia los valores del request al usuario original
                await _context.SaveChangesAsync();
                return Ok(usuarioO);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar los datos: {ex.Message}");
            }
        }

        // devuelve el nombre y los conteos de tránsitos y adopciones del usuario logueado
        [HttpGet("resumen")]
        [Authorize]
        public async Task<IActionResult> Resumen()
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await _context.Usuarios
                    .Include(x => x.Rol)
                    .FirstOrDefaultAsync(x => x.Email == emailToken);

                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                // IdEstado 5 = "Transitado" en estadotransito
                var cantidadTransitos = await _context.SolicitudesTransito
                    .CountAsync(x => x.IdUsuario == usuario.IdUsuario && x.IdEstado == 5);

                // IdEstado 4 = "Adoptado" en estadoadopcion
                var cantidadAdopciones = await _context.SolicitudesAdopcion
                    .CountAsync(x => x.IdUsuario == usuario.IdUsuario && x.IdEstado == 4);

                return Ok(new
                {
                    nombre = usuario.Nombre,
                    apellido = usuario.Apellido,
                    idRol = usuario.IdRol,
                    rol = usuario.Rol?.TipoRol,
                    sobreMi = usuario.SobreMi,
                    transitos = cantidadTransitos,
                    adopciones = cantidadAdopciones
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("actualizarClave")]
        [Authorize]
        public async Task<IActionResult> ActualizarClave([FromBody] CambiarClaveRequest request)
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == emailToken);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                if (!_passwordService.VerifyPassword(request.ClaveAntigua, usuario.Clave))
                {
                    return BadRequest("Clave antigua incorrecta");
                }

                usuario.Clave = _passwordService.HashPassword(request.ClaveNueva);
                await _context.SaveChangesAsync();
                return Ok("Clave actualizada correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}