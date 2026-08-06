using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("Mascotas")]
    public class Mascota
    {
        [Key]
        public int? IdMascota { get; set; }

        [MaxLength(50)]
        public string? Nombre { get; set; }

        [MaxLength(50)]
        public string? Especie { get; set; }

        [MaxLength(50)]
        public string? Raza { get; set; }
        public int? Edad { get; set; }

        [MaxLength(50)]
        public string? Tamanio { get; set; }

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public DateTime? FechaPublicacion { get; set; }

        [ForeignKey("IdUsuario")]
        public int? IdUsuario { get; set; }

        [ForeignKey("IdEstado")]
        public int? IdEstado { get; set; }


    }
}