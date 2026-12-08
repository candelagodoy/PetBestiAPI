namespace PetBestiAPI.DTOs.Response
{
    public class MascotaTransitadaResponse : MascotaCardResponse
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public bool EnCurso { get; set; }
    }
}
