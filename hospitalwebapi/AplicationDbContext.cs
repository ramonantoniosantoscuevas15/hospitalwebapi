using hospitalwebapi.Entidades;
using hospitalwebapi.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace hospitalwebapi
{
    public class AplicationDbContext:DbContext
    {
        public AplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyUtcDateTimeConverter();


        }
        public DbSet<Paciente> Pacientes { get; set; }
    }
}
