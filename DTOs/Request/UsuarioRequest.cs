using System.ComponentModel.DataAnnotations;

namespace PetBestiAPI.DTOs.Request
{
    public class UsuarioRequest
    {
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El campo Email debe ser una dirección de correo electrónico válida.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "El campo Contraseña es obligatorio.")]
        public string? Clave { get; set; }
    }
}
