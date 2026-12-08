using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("mascota")]
    public class Mascota
    {
        [Key]
        public int IdMascota { get; set; }

        [MaxLength(50)]
        public string? Nombre { get; set; }

        [MaxLength(50)]
        public string? Especie { get; set; }

        [MaxLength(50)]
        public string? Raza { get; set; }
        public int? Edad { get; set; }

        [MaxLength(20)]
        public string? UnidadEdad { get; set; }

        [MaxLength(50)]
        public string? Tamanio { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [MaxLength(100)]
        public string? Foto { get; set; }

        [NotMapped]
        public IFormFile? FotoFile { get; set; }

        public DateTime? FechaPublicacion { get; set; }

        public int? IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public int? IdEstado { get; set; }

        [ForeignKey("IdEstado")]
        public EstadoMascota? Estado { get; set; }
    }
}
