using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using PetBestiAPI.Models;
using Microsoft.IdentityModel.Tokens;

namespace PetBestiAPI.Services
{
    public class TokenService
    {
        public string GenerarToken(IConfiguration configuration, Usuario usuario)
        {
            var secreto = configuration["TokenAuthentication:SecretKey"];
            if (string.IsNullOrEmpty(secreto))
                throw new Exception("Falta configurar TokenAuthentication:Secret");
            var key = new SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(secreto));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, usuario.Email ?? string.Empty),
                        new Claim("FullName", usuario.Nombre + " " + usuario.Apellido),
                        new Claim(ClaimTypes.Role, usuario.Rol?.TipoRol ?? string.Empty),
                    };

            var token = new JwtSecurityToken(
                issuer: configuration["TokenAuthentication:Issuer"],
                audience: configuration["TokenAuthentication:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credenciales
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}