using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("SolicitudesTransito")]
    public class SolicitudTransito
    {
        [Key]

        public int IdTransito { get; set; }

        [ForeignKey("IdUsuario")]
        public int? IdUsuario { get; set; }

        [ForeignKey("IdMascota")]
        public int? IdMascota { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [ForeignKey("IdEstado")]
        public int? IdEstado { get; set; }
    }
}