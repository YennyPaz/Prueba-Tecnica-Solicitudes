using Solicitudes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Solicitudes.Infrastructure.Persistence
{
    public class SolicitudDbContext:DbContext
    {
        public DbSet<Solicitud> Solicitudes => Set<Solicitud>();

        public SolicitudDbContext(DbContextOptions<SolicitudDbContext> options) : base(options) 
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Solicitud>(builder =>
            {
                builder.ToTable("Solicitudes");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.Descripcion)
                       .IsRequired()
                       .HasMaxLength(500);

                builder.Property(x => x.Estado)
                       .HasConversion<int>()
                       .IsRequired();

                builder.Property(x => x.FechaCreacion)
                       .IsRequired();
            });
        }
    }
}
