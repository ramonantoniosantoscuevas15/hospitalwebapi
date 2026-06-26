using hospitalwebapi.Entidades;
using hospitalwebapi.Utilidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace hospitalwebapi
{
    public class AplicationDbContext : IdentityDbContext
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
