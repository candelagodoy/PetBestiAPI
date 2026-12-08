using System.ComponentModel.DataAnnotations;

namespace PetBestiAPI.DTOs.Request
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Apellido es obligatorio.")]
        [MaxLength(50)]
        public string Apellido { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Direccion { get; set; }

        [MaxLength(100)]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El campo Email debe ser una dirección de correo electrónico válida.")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo Contraseña es obligatorio.")]
        [MaxLength(100)]
        public string Clave { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? SobreMi { get; set; }
    }
}
