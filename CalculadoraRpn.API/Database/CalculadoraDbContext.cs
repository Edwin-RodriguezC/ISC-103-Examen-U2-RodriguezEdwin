using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Database
{
    public class CalculadoraDbContext : DbContext
    {
        public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options) : base(options)
        {
        }

        public DbSet<OperacionEntity> Operaciones => Set<OperacionEntity>();

        public DbSet<PasoEntity> Pasos => Set<PasoEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Al eliminar una operación se eliminan también sus pasos (borrado en cascada).
            modelBuilder.Entity<PasoEntity>()
                .HasOne(p => p.Operacion)
                .WithMany(o => o.Pasos)
                .HasForeignKey(p => p.OperacionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
