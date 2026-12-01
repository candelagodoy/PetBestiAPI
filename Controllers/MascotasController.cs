using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetBestiAPI.Models;

namespace PetBestiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MascotasController : ControllerBase
    {
        private readonly DataContext context;
        private readonly IConfiguration configuration;

        public MascotasController(DataContext _context, IConfiguration _configuration)
        {
            context = _context;
            configuration = _configuration;
        }

        // Obtiene las mascotas publicadas por el usuario logueado (Pestaña "Mascotas")
        [HttpGet]
        public async Task<IActionResult> getMascotas()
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

                var mascotas = await context.Mascotas
                    .Include(x => x.Estado)
                    .Where(x => x.IdUsuario == usuario.IdUsuario)
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Obtiene todas las mascotas disponibles para la vista "Explorar"
        [HttpGet("explorar")]
        public async Task<IActionResult> explorarMascotas()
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

                var mascotas = await context.Mascotas
                    .Include(x => x.Estado)
                    .Include(x => x.Usuario)
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Actualiza el estado de una mascota del usuario logueado
        [HttpPut("actualizarEstado")]
        public async Task<IActionResult> actualizarEstado([FromBody] Mascota mascota)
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

                var mascotaOriginal = await context.Mascotas.FindAsync(mascota.IdMascota); // mascota de la base
                if (mascotaOriginal == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                if (mascotaOriginal.IdUsuario != usuario.IdUsuario) // verificar que el usuario sea el duenio de la mascota
                {
                    return BadRequest("Mascota no pertenece al usuario");
                }

                mascotaOriginal.IdEstado = mascota.IdEstado; // solo seteo el estado
                await context.SaveChangesAsync();
                return Ok("Mascota actualizada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Carga una nueva mascota con imagen en wwwroot/cargadas
        [HttpPost("cargarMascota")]
        public async Task<IActionResult> cargarMascota([FromForm] Mascota mascota)
        {
            try
            {
                var imagen = mascota.FotoFile;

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

                mascota.IdEstado = 7; // 1 = Ingresado(requiere aprobacion)
                mascota.IdUsuario = usuario.IdUsuario;
                mascota.FechaPublicacion = DateTime.Now;

                if (imagen != null && imagen.Length > 0) // verifico que la foto no este vacia
                {
                    string carpetaCarga = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cargadas"); // construyo ruta
                    if (!Directory.Exists(carpetaCarga))
                    {
                        Directory.CreateDirectory(carpetaCarga);
                    }

                    string nombreArchivoUnico = Guid.NewGuid().ToString() + Path.GetExtension(imagen.FileName); // genero un nombre unico para el archivo
                    string rutaArchivo = Path.Combine(carpetaCarga, nombreArchivoUnico); // la ruta completa del archivo

                    using (var stream = new FileStream(rutaArchivo, FileMode.Create)) // crea el flujo de archivos
                    {
                        await imagen.CopyToAsync(stream);
                    }

                    mascota.Foto = nombreArchivoUnico; // asigno el nombre unico a la mascota
                }

                context.Mascotas.Add(mascota);

                await context.SaveChangesAsync();

                return Ok(mascota);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Busca una mascota por su ID (Vista Detalle de Mascota)
        [HttpGet("buscarPorId/{idMascota}")]
        public async Task<IActionResult> buscarPorId(int idMascota)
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

                var mascota = await context.Mascotas
                    .Include(x => x.Estado)
                    .Include(x => x.Usuario)
                    .FirstOrDefaultAsync(x => x.IdMascota == idMascota); // busco la mascota en la base

                if (mascota == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                return Ok(mascota);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
