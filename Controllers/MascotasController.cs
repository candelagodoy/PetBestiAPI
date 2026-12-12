using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetBestiAPI.DTOs.Request;
using PetBestiAPI.DTOs.Response;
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

        [HttpGet]
        public async Task<IActionResult> getMascotas()//mascotas publicadas por el usuario logueado
        {
            try
            {
                string? emailToken = User.Identity?.Name; // verificar el usuario logeado del token
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = await context.Usuarios.FirstOrDefaultAsync(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var mascotas = await ProyectarCards(
                        context.Mascotas
                            .AsNoTracking()
                            .Where(x => x.IdUsuario == usuario.IdUsuario)
                            .OrderByDescending(x => x.FechaPublicacion)
                            .ThenByDescending(x => x.IdMascota))
                    .ToListAsync();//recien aca se ejecuta la consulta

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("explorar")]
        public async Task<IActionResult> explorarMascotas()//todas las mascotas
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken); // verificar el usuario
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var mascotas = await ProyectarCards(
                        context.Mascotas
                            .AsNoTracking()
                            .Where(x => x.IdEstado == 2 || x.IdEstado == 3 || x.IdEstado == 1))
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("recienLlegados")]
        public async Task<IActionResult> recienLlegados([FromQuery] int cantidad = 3)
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

                if (cantidad <= 0)
                {
                    cantidad = 3;
                }

                var mascotas = await ProyectarCards(
                        context.Mascotas
                            .AsNoTracking()
                            .Where(x => x.IdEstado == 2 || x.IdEstado == 3 || x.IdEstado == 1)
                            .OrderByDescending(x => x.FechaPublicacion)
                            .ThenByDescending(x => x.IdMascota)
                            .Take(cantidad))
                    .ToListAsync();

                return Ok(mascotas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private static IQueryable<MascotaCardResponse> ProyectarCards(IQueryable<Mascota> query)
        {
            return MascotaCardResponse.ProjectFrom(query);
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

                // el publicador solo puede dar de baja (6); los demás estados los asignan el admin o las solicitudes
                if (mascota.IdEstado != 6)
                {
                    return BadRequest("Solo se permite dar de baja la mascota (estado 6)");
                }

                if (mascotaOriginal.IdEstado == 4 || mascotaOriginal.IdEstado == 5)
                {
                    return BadRequest("La mascota ya fue adoptada o transitada");
                }

                if (mascotaOriginal.IdEstado == 6)
                {
                    return BadRequest("La mascota ya está dada de baja");
                }

                mascotaOriginal.IdEstado = 6; // De baja
                await context.SaveChangesAsync();
                return Ok("Mascota actualizada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Aprueba una mascota ingresada solo administradores
        [HttpPut("aprobar/{idMascota}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> aprobarMascota(int idMascota, [FromQuery] int idEstado)
        {
            try
            {
                // al aprobar el admin solo puede dejarla en 1 Disponible, 2 En adopción, 3 En tránsito, 6 De baja
                // (4 Adoptado y 5 Transitado se asignan en las solicitudes, 6 De baja la da el publicador tambien, 7 Ingresado es el inicial)
                var estadosPermitidos = new[] { 1, 2, 3, 6 };
                if (!estadosPermitidos.Contains(idEstado))
                {
                    return BadRequest("Estado de destino no válido. Use 1 (Disponible), 2 (En adopción), 3 (En tránsito) o 6 (De baja)");
                }

                var mascota = await context.Mascotas.FindAsync(idMascota);
                if (mascota == null)
                {
                    return NotFound("Mascota no encontrada");
                }

                if (mascota.IdEstado != 7)
                {
                    return BadRequest("La mascota no está pendiente de aprobación");
                }

                mascota.IdEstado = idEstado;
                await context.SaveChangesAsync();
                return Ok("Mascota aprobada correctamente");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("cargarMascota")]
        public async Task<IActionResult> cargarMascota([FromForm] CargarMascotaRequest request)
        {
            try
            {
                var imagen = request.FotoFile;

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

                var mascota = new Mascota
                {
                    Nombre = request.Nombre,
                    Especie = request.Especie,
                    Raza = request.Raza,
                    Edad = request.Edad,
                    UnidadEdad = request.UnidadEdad,
                    Tamanio = request.Tamanio,
                    Descripcion = request.Descripcion,
                    IdEstado = 7, // 7 = Ingresado(requiere aprobacion)
                    IdUsuario = usuario.IdUsuario,
                    FechaPublicacion = DateTime.Now
                };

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


        [HttpGet("buscarPorId/{idMascota}")]
        public async Task<IActionResult> buscarPorId(int idMascota)
        {
            try
            {
                string? emailToken = User.Identity?.Name;
                if (emailToken == null)
                {
                    return Unauthorized("Usuario no autorizado");
                }

                var usuario = context.Usuarios.FirstOrDefault(x => x.Email == emailToken);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var mascota = await context.Mascotas
                    .Include(x => x.Estado)
                    .Include(x => x.Usuario)
                    .FirstOrDefaultAsync(x => x.IdMascota == idMascota);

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
