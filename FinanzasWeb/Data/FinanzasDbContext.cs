using Microsoft.EntityFrameworkCore;
using FinanzasWeb.Models;

namespace FinanzasWeb.Data
{
    public class FinanzasDbContext : DbContext
    {
        public FinanzasDbContext(DbContextOptions<FinanzasDbContext> options) : base(options)
        {
        }

        public DbSet<Cuenta> Cuentas { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;
        public DbSet<Deuda> Deudas { get; set; } = null!;
        public DbSet<CuentaPorCobrar> CuentasPorCobrar { get; set; } = null!;
        public DbSet<Movimiento> Movimientos { get; set; } = null!;
        public DbSet<PresupuestoPeriodo> Presupuestos { get; set; } = null!;
        public DbSet<MantenimientoVehiculo> MantenimientosVehiculo { get; set; } = null!;
        public DbSet<CierreContable> CierresContables { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<GastoFijo> GastosFijos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relaciones de Movimiento con Cuentas (Origen y Destino)
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.CuentaOrigen)
                .WithMany()
                .HasForeignKey(m => m.CuentaOrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.CuentaDestino)
                .WithMany()
                .HasForeignKey(m => m.CuentaDestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Deuda)
                .WithMany()
                .HasForeignKey(m => m.DeudaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.CuentaPorCobrar)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(m => m.CuentaPorCobrarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Folio Unico
            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => m.Folio)
                .IsUnique();
        }
    }
}
