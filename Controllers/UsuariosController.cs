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
        //[AllowAnonymous]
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

            // Devolver datos básicos del usuario junto con el token
            // Así la app mobile no necesita hacer una llamada extra para mostrar el nombre
            var response = new UsuarioResponse
            {
                Token = token,
                IdUsuario = usuario.IdUsuario.ToString(),
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Rol = usuario.Rol?.TipoRol
            };

            return Ok(response);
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
            usuario.IdRol = 1; // 1 = "registrado" (estado inicial)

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
                string? emailToken = User.Identity?.Name; // email del usuario autenticado
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuarioO = await _context.Usuarios.FirstOrDefaultAsync(x => x.Email == emailToken); // busca el usuario en la base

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

                _context.Entry(usuarioO).CurrentValues.SetValues(usuario); // copia los valores del request al usuario original
                await _context.SaveChangesAsync();
                return Ok("Datos actualizados correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al actualizar los datos: {ex.Message}");
            }
        }

        // Dashboard home: devuelve el nombre y los conteos de tránsitos y adopciones del usuario logueado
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
                    transitos = cantidadTransitos,
                    adopciones = cantidadAdopciones
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Botón "Sé adoptante o tránsito": cambia el rol del usuario de "registrado" (1) a "en_revision" (2)
        [HttpPut("solicitarAprobacion")]
        [Authorize]
        public async Task<IActionResult> SolicitarAprobacion()
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(x => x.Email == emailToken);

                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                if (usuario.IdRol == 2)
                {
                    return BadRequest("Tu solicitud ya está en revisión.");
                }

                if (usuario.IdRol == 3)
                {
                    return BadRequest("Tu perfil ya está aprobado.");
                }

                usuario.IdRol = 2; // 2 = "en_revision"
                await _context.SaveChangesAsync();

                return Ok(new { message = "Solicitud enviada. Tu perfil quedó en revisión." });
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