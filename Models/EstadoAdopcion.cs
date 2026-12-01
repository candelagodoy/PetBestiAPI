using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("estadoadopcion")]
    public class EstadoAdopcion
    {
        [Key]
        public int IdEstado { get; set; }

        [MaxLength(50)]
        public string? NombreEstado { get; set; }
    }
}
