using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetBestiAPI.DTOs.Response;
using PetBestiAPI.Models;

namespace PetBestiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SolicitudesAdopcionController : ControllerBase
    {
        private readonly DataContext context;
        private readonly IConfiguration configuration;

        public SolicitudesAdopcionController(DataContext _context, IConfiguration _configuration)
        {
            context = _context;
            configuration = _configuration;
        }

        // Vista "Mis adopciones": Obtiene las solicitudes de adopción del usuario logueado
        [HttpGet]
        public async Task<IActionResult> getSolicitudesAdopcion()
        {
            try
            {
                string? emailToken = User.Identity?.Name; // verificar el usuario logeado del token
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var solicitudes = await context.SolicitudesAdopcion
                    .Include(x => x.Mascota)
                    .Include(x => x.Estado)
                    .Where(x => x.IdUsuario == usuario.IdUsuario && x.IdEstado != 4) // excluye las ya adoptadas (4)
                    .ToListAsync();

                return Ok(solicitudes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Obtiene las mascotas adoptadas por el usuario logueado (IdEstado 4 = "Adoptado" en estadoadopcion)
        [HttpGet("mascotasAdoptadas")]
        public async Task<IActionResult> getMascotasAdoptadas()
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await context.Usuarios.FirstOrDefaultAsync(x => x.Email == emailToken);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var mascotas = await MascotaCardResponse.ProjectFrom(
                        context.SolicitudesAdopcion
                            .AsNoTracking()
                            .Where(x => x.IdUsuario == usuario.IdUsuario && x.IdEstado == 4 && x.Mascota != null)
                            .OrderByDescending(x => x.FechaSolicitud)
                            .ThenByDescending(x => x.IdAdopcion)
                            .Select(x => x.Mascota!))
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Concreta una adopción: la solicitud pasa a Adoptado (4), la mascota a Adoptada (4)
        // y las demás solicitudes pendientes (1) de esa mascota pasan a Denegada (3)
        [HttpPut("cambiarEstadoAdopcion/{idAdopcion}")]
        public async Task<IActionResult> cambiarEstadoAdopcion(int idAdopcion)
        {
            try
            {
                string? emailToken = User.Identity?.Name; // verificar el usuario logeado del token
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var solicitud = await context.SolicitudesAdopcion
                    .Include(x => x.Mascota)
                    .FirstOrDefaultAsync(x => x.IdAdopcion == idAdopcion);

                if (solicitud == null)
                {
                    return NotFound("Solicitud de adopción no encontrada");
                }

                if (solicitud.Mascota == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                if (solicitud.IdEstado != 1) // solo se puede concretar una solicitud pendiente
                {
                    return BadRequest("Solo se puede concretar una solicitud en estado pendiente");
                }

                if (solicitud.Mascota.IdEstado == 4 || solicitud.Mascota.IdEstado == 5)
                {
                    return BadRequest("La mascota ya fue adoptada o transitada");
                }

                solicitud.IdEstado = 4; // Adoptado
                solicitud.Mascota.IdEstado = 4; // Adoptada

                var otrasPendientes = await context.SolicitudesAdopcion
                    .Where(x => x.IdMascota == solicitud.IdMascota
                             && x.IdAdopcion != solicitud.IdAdopcion
                             && x.IdEstado == 1)
                    .ToListAsync();

                foreach (var otra in otrasPendientes)
                {
                    otra.IdEstado = 3; // Denegada
                }

                // también deniega las solicitudes de tránsito pendientes de esa mascota
                var transitosPendientes = await context.SolicitudesTransito
                    .Where(x => x.IdMascota == solicitud.IdMascota && x.IdEstado == 1)
                    .ToListAsync();

                foreach (var t in transitosPendientes)
                {
                    t.IdEstado = 3; // Denegada
                }

                await context.SaveChangesAsync();
                return Ok("Adopción concretada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Crea una nueva solicitud de adopción (Botón "Solicitar adopción")
        [HttpPost("cargarSolicitud")]
        public async Task<IActionResult> cargarSolicitud([FromBody] SolicitudAdopcion solicitud)
        {
            try
            {
                string? emailToken = User.Identity?.Name; // verificar el usuario logeado del token
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                if (!usuario.TienePerfilCompleto())
                {
                    return BadRequest("Para realizar una solicitud debes completar tu dirección, teléfono y sobre mí en tu perfil.");
                }

                var mascota = await context.Mascotas.FindAsync(solicitud.IdMascota); // verifico que la mascota exista
                if (mascota == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                if (mascota.IdEstado == 4 || mascota.IdEstado == 5) // ya adoptada o transitada
                {
                    return BadRequest("La mascota ya no está disponible");
                }

                // evita que el mismo usuario envíe otra solicitud para la misma mascota (se ignoran las denegadas)
                bool yaSolicitada = await context.SolicitudesAdopcion.AnyAsync(x =>
                    x.IdUsuario == usuario.IdUsuario &&
                    x.IdMascota == solicitud.IdMascota &&
                    x.IdEstado != 3);

                if (yaSolicitada)
                {
                    return Conflict("Ya enviaste una solicitud de adopción para esta mascota.");
                }


                solicitud.IdUsuario = usuario.IdUsuario;
                solicitud.FechaSolicitud = DateTime.Now;
                solicitud.IdEstado = 1; // estado inicial por defecto

                context.SolicitudesAdopcion.Add(solicitud);

                await context.SaveChangesAsync();

                return Ok(solicitud);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Busca una solicitud de adopción por su ID
        [HttpGet("buscarPorId/{idAdopcion}")]
        public async Task<IActionResult> buscarPorId(int idAdopcion)
        {
            try
            {
                string? emailToken = User.Identity?.Name; // verificar el usuario logeado del token
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var solicitud = await context.SolicitudesAdopcion
                    .Include(x => x.Mascota)
                    .Include(x => x.Estado)
                    .FirstOrDefaultAsync(x => x.IdAdopcion == idAdopcion); // busco la solicitud en la base

                if (solicitud == null)
                {
                    return NotFound("Solicitud de adopción no encontrada");
                }

                if (solicitud.IdUsuario != usuario.IdUsuario && solicitud.Mascota?.IdUsuario != usuario.IdUsuario)
                {
                    return BadRequest("Solicitud no pertenece al usuario");
                }

                return Ok(solicitud);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
