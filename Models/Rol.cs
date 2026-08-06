using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("roles")]
    public class Rol
    {
        [Key]
        public int? IdRol { get; set; }

        [MaxLength(50)]
        public string? TipoRol { get; set; }

    }
}