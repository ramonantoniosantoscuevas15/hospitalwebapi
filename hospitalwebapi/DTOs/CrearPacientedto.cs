using System.ComponentModel.DataAnnotations;

namespace hospitalwebapi.DTOs
{
    public class CrearPacientedto
    {
        public required string nombre { get; set; }
        public DateTime fechanacimiento { get; set; }
        public required double cedula { get; set; }
        public required string correo { get; set; }
        public string? genero { get; set; }
        public required double telefono { get; set; }
        public required string direccion { get; set; }
        public string? sangre { get; set; }
        public string? estado { get; set; }
        public required string hospital { get; set; }
        public required string nombredoctor { get; set; }
        public required string motivo { get; set; }
        public string? alergias { get; set; }
        public string? notasmedicas { get; set; }
        public required string nombrecontacto { get; set; }
        public required double telefonocontacto { get; set; }
    }
}
