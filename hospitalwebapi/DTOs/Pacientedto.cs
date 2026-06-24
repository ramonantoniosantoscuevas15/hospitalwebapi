namespace hospitalwebapi.DTOs
{
    public class Pacientedto
    {
        public  int id { get; set; }
        public string nombre { get; set; } = null!;
        public DateTime fechanacimiento { get; set; }
        public  double cedula { get; set; }
        public string correo { get; set; } = null!;
        public string? genero { get; set; }
        public  double telefono { get; set; }
        public string direccion { get; set; } = null!;
        public string? sangre { get; set; }
        public string? estado { get; set; }
        public string hospital { get; set; } = null!;   
        public  string nombredoctor { get; set; } = null!;
        public string motivo { get; set; } = null!;
        public string? alergias { get; set; }
        public string? notasmedicas { get; set; }
        public string nombrecontacto { get; set; } = null!;
        public  double telefonocontacto { get; set; }
    }
}
