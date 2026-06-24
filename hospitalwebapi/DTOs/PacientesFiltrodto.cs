namespace hospitalwebapi.DTOs
{
    public class PacientesFiltrodto
    {
        public int Pagina { get; set; }
        public int RecordsPorPagina { get; set; }
        internal Paginaciondto Paginacion
        {
            get
            {
                return new Paginaciondto()
                {
                    pagina = Pagina,
                    RecordsPorPagina = RecordsPorPagina
                };
            }
        }
        public string? nombre { get; set; }
    }
}
