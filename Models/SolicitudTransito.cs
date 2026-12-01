using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetBestiAPI.Models
{
    [Table("solicitudtransito")]
    public class SolicitudTransito
    {
        [Key]

        public int IdTransito { get; set; }

        public int? IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public int? IdMascota { get; set; }

        [ForeignKey("IdMascota")]
        public Mascota? Mascota { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public int? IdEstado { get; set; }

        [ForeignKey("IdEstado")]
        public EstadoTransito? Estado { get; set; }
    }
}