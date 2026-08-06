using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("SolicitudesAdopcion")]
    public class SolicitudAdopcion
    {
        [Key]
        public int? IdAdopcion { get; set; }

        [ForeignKey("IdUsuario")]
        public int? IdUsuario { get; set; }

        [ForeignKey("IdMascota")]
        public int? IdMascota { get; set; }

        public DateTime? FechaSolicitud { get; set; }

        [ForeignKey("IdEstado")]
        public int? IdEstado { get; set; }
    }
}