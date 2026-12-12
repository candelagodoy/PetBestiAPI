using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PetBestiAPI.Models
{
    [Table("usuario")]
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [MaxLength(50)]
        public string? Nombre { get; set; }
        [MaxLength(50)]
        public string? Apellido { get; set; }
        [MaxLength(100)]
        public string? Direccion { get; set; }
        [MaxLength(100)]
        public string? Telefono { get; set; }
        [MaxLength(100)]
        public string? Email { get; set; }
        [JsonIgnore]//para que nongun json incluya la clave
        [MaxLength(100)]
        public string? Clave { get; set; }
        [MaxLength(500)]
        public string? SobreMi { get; set; }
        public Boolean? Estado { get; set; }
        public DateTime? FechaRegistro { get; set; }

        public int? IdRol { get; set; }
        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }

        // Verifica si el usuario completó los datos requeridos para solicitar adopciones o tránsitos.
        public bool TienePerfilCompleto()
        {
            return !string.IsNullOrWhiteSpace(Direccion)
                && !string.IsNullOrWhiteSpace(Telefono)
                && !string.IsNullOrWhiteSpace(SobreMi);
        }
    }
}