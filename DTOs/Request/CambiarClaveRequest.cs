using System.ComponentModel.DataAnnotations;

namespace PetBestiAPI.DTOs.Request
{
    public class CambiarClaveRequest
    {
        [Required(ErrorMessage = "La clave antigua es obligatoria.")]
        public string ClaveAntigua { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave nueva es obligatoria.")]
        public string ClaveNueva { get; set; } = string.Empty;
    }
}
