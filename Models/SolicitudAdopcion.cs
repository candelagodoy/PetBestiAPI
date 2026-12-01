using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("solicitudadopcion")]
    public class SolicitudAdopcion
    {
        [Key]
        public int IdAdopcion { get; set; }

        public int? IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public int? IdMascota { get; set; }

        [ForeignKey("IdMascota")]
        public Mascota? Mascota { get; set; }

        public DateTime? FechaSolicitud { get; set; }

        public int? IdEstado { get; set; }

        [ForeignKey("IdEstado")]
        public EstadoAdopcion? Estado { get; set; }
    }
}