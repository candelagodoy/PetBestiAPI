using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("estadomascota")]
    public class EstadoMascota
    {
        [Key]
        public int IdEstado { get; set; }

        [MaxLength(50)]
        public string? NombreEstado { get; set; }
    }
}
