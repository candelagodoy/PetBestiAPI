using PetBestiAPI.Models;

namespace PetBestiAPI.DTOs.Response
{
    public class MascotaCardResponse
    {
        public int IdMascota { get; set; }
        public string? Nombre { get; set; }
        public string? Especie { get; set; }
        public string? Raza { get; set; }
        public int? Edad { get; set; }
        public string? UnidadEdad { get; set; }
        public string? Tamanio { get; set; }
        public string? Foto { get; set; }
        public DateTime? FechaPublicacion { get; set; }
        public int? IdEstado { get; set; }
        public string? NombreEstado { get; set; }

        public static IQueryable<MascotaCardResponse> ProjectFrom(IQueryable<Mascota> query)
        {
            return query.Select(x => new MascotaCardResponse
            {
                IdMascota = x.IdMascota,
                Nombre = x.Nombre,
                Especie = x.Especie,
                Raza = x.Raza,
                Edad = x.Edad,
                UnidadEdad = x.UnidadEdad,
                Tamanio = x.Tamanio,
                Foto = x.Foto,
                FechaPublicacion = x.FechaPublicacion,
                IdEstado = x.IdEstado,
                NombreEstado = x.Estado != null ? x.Estado.NombreEstado : null
            });
        }
    }
}
