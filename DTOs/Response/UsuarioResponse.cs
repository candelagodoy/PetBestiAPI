using System.ComponentModel.DataAnnotations;

namespace PetBestiAPI.DTOs.Response
{
    public class UsuarioResponse
    {
        public string? Token { get; set; }
        public string? IdUsuario { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }
        public string? Rol { get; set; }
        public string? SobreMi { get; set; }
    }
}