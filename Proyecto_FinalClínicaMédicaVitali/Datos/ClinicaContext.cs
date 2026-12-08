using Microsoft.EntityFrameworkCore;
using Proyecto_FinalClínicaMédicaVitali.Modelo;

namespace Proyecto_FinalClínicaMédicaVitali.Datos
{
    public sealed class ClinicaContext : DbContext
    {
        public ClinicaContext(DbContextOptions<ClinicaContext> options)
            : base(options)
        {
        }

        public DbSet<Medico> Medicos => Set<Medico>();
        public DbSet<CitaMedica> Citas => Set<CitaMedica>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Medico>(entity =>
            {
                entity.HasKey(medico => medico.IDMedico);
                entity.Property(medico => medico.IDMedico).ValueGeneratedNever();
            });

            modelBuilder.Entity<CitaMedica>(entity =>
            {
                entity.HasKey(cita => cita.IDCitaMedica);
                entity.Property(cita => cita.IDCitaMedica).ValueGeneratedNever();
            });
        }
    }
}
