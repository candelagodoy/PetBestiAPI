using System.ComponentModel.DataAnnotations;

namespace PetBestiAPI.DTOs.Request
{
    public class CargarMascotaRequest
    {
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Especie es obligatorio.")]
        [MaxLength(50)]
        public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Raza es obligatorio.")]
        [MaxLength(50)]
        public string Raza { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Edad es obligatorio.")]
        public int? Edad { get; set; }

        [Required(ErrorMessage = "El campo UnidadEdad es obligatorio.")]
        [MaxLength(20)]
        public string UnidadEdad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Tamanio es obligatorio.")]
        [MaxLength(50)]
        public string Tamanio { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Descripcion es obligatorio.")]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La foto es obligatoria.")]
        public IFormFile? FotoFile { get; set; }
    }
}
