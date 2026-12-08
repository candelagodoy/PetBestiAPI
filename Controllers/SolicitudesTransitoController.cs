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
    public class SolicitudesTransitoController : ControllerBase
    {
        private readonly DataContext context;
        private readonly IConfiguration configuration;

        public SolicitudesTransitoController(DataContext _context, IConfiguration _configuration)
        {
            context = _context;
            configuration = _configuration;
        }

        // Vista "Mis tránsitos": Obtiene los tránsitos del usuario logueado
        [HttpGet]
        public async Task<IActionResult> getSolicitudesTransito()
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

                var transitos = await context.SolicitudesTransito
                    .Include(x => x.Mascota)
                    .Include(x => x.Estado)
                    .Where(x => x.IdUsuario == usuario.IdUsuario)
                    .ToListAsync();

                return Ok(transitos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Obtiene las mascotas transitadas por el usuario logueado (IdEstado 5 = "Transitado" en estadotransito)
        [HttpGet("mascotasTransitadas")]
        public async Task<IActionResult> getMascotasTransitadas([FromQuery] bool soloActivos = false)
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

                var ahora = DateTime.Now;
                var query = context.SolicitudesTransito
                    .AsNoTracking()
                    .Where(x => x.IdUsuario == usuario.IdUsuario && x.IdEstado == 5 && x.Mascota != null);

                if (soloActivos)
                {
                    query = query.Where(x => x.FechaFin == null || x.FechaFin >= ahora);
                }

                var mascotas = await query
                    .OrderByDescending(x => x.FechaInicio)
                    .ThenByDescending(x => x.IdTransito)
                    .Select(x => new MascotaTransitadaResponse
                    {
                        IdMascota = x.Mascota!.IdMascota,
                        Nombre = x.Mascota.Nombre,
                        Especie = x.Mascota.Especie,
                        Raza = x.Mascota.Raza,
                        Edad = x.Mascota.Edad,
                        UnidadEdad = x.Mascota.UnidadEdad,
                        Tamanio = x.Mascota.Tamanio,
                        Foto = x.Mascota.Foto,
                        FechaPublicacion = x.Mascota.FechaPublicacion,
                        IdEstado = x.Mascota.IdEstado,
                        NombreEstado = x.Mascota.Estado != null ? x.Mascota.Estado.NombreEstado : null,
                        FechaInicio = x.FechaInicio,
                        FechaFin = x.FechaFin,
                        EnCurso = x.FechaFin == null || x.FechaFin >= ahora
                    })
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Actualiza el estado de una solicitud de tránsito (por parte del dueño de la mascota)
        [HttpPut("actualizarEstado")]
        public async Task<IActionResult> actualizarEstado([FromBody] SolicitudTransito transito)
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

                var transitoOriginal = await context.SolicitudesTransito
                    .Include(x => x.Mascota)
                    .FirstOrDefaultAsync(x => x.IdTransito == transito.IdTransito); // transito de la base

                if (transitoOriginal == null)
                {
                    return NotFound("Solicitud de tránsito no encontrada");
                }

                if (transitoOriginal.Mascota?.IdUsuario != usuario.IdUsuario) // verificar que el usuario sea el duenio de la mascota
                {
                    return BadRequest("La mascota no pertenece al usuario");
                }

                transitoOriginal.IdEstado = transito.IdEstado; // solo seteo el estado
                await context.SaveChangesAsync();
                return Ok("Solicitud de tránsito actualizada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Crea una nueva solicitud de tránsito (Botón "Tránsito")
        [HttpPost("cargarSolicitud")]
        public async Task<IActionResult> cargarSolicitud([FromBody] SolicitudTransito transito)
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

                var mascota = await context.Mascotas.FindAsync(transito.IdMascota); // verifico que la mascota exista
                if (mascota == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                transito.IdUsuario = usuario.IdUsuario;
                transito.FechaInicio = transito.FechaInicio ?? DateTime.Now;
                transito.IdEstado = 1; // estado inicial por defecto

                context.SolicitudesTransito.Add(transito);

                await context.SaveChangesAsync();

                return Ok(transito);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Busca una solicitud de tránsito por su ID
        [HttpGet("buscarPorId/{idTransito}")]
        public async Task<IActionResult> buscarPorId(int idTransito)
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

                var transito = await context.SolicitudesTransito
                    .Include(x => x.Mascota)
                    .Include(x => x.Estado)
                    .FirstOrDefaultAsync(x => x.IdTransito == idTransito); // busco el transito en la base

                if (transito == null)
                {
                    return NotFound("Solicitud de tránsito no encontrada");
                }

                if (transito.IdUsuario != usuario.IdUsuario && transito.Mascota?.IdUsuario != usuario.IdUsuario)
                {
                    return BadRequest("Solicitud de tránsito no pertenece al usuario");
                }

                return Ok(transito);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
