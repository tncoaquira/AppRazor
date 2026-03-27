using AppRazor.src.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppRazor.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
       public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<Movimiento> Movimientos{ get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Aplicar todas las configuraciones del assembly
            builder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);

            //configuracion
            builder.Entity<Movimiento>()
                .HasKey(c => new { c.Fecha, c.NroCuenta });

            builder.Entity<Cuenta>()
                .HasKey(c => new { c.NroCuenta });

            builder.Entity<Movimiento>(x =>
            {
                x.HasOne(y => y.Cuenta)
                 .WithMany(y => y.Movimientos)
                 .HasForeignKey(y => y.NroCuenta)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }

}