using System.ComponentModel.DataAnnotations;

namespace hospitalwebapi.Entidades
{
    public class Paciente
    {
        public int id { get; set; }
        [Required]
        [StringLength(30)]
        public required string nombre { get; set; }
        public DateTime fechanacimiento { get; set; }
        public required double cedula { get; set; }
        [StringLength(50)]
        public required string correo { get; set; }
        public string? genero { get; set; }
        public required double telefono { get; set; }
        public required string direccion { get; set; }
        public string? sangre { get; set; }
        public string? estado { get; set; }
        [StringLength(50)]
        public required string hospital { get; set; }
        [StringLength(30)]
        public required string nombredoctor { get; set; }
        [StringLength(30)]
        public required string motivo { get; set; }
        public string? alergias { get; set; }
        public string? notasmedicas { get; set; }
        public required string nombrecontacto { get; set; }
        public required double telefonocontacto { get; set; }
    }
}
