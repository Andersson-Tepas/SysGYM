using Microsoft.EntityFrameworkCore;
using SysGym.Domain.Entities;

namespace SysGym.Infrastructure.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options)
            : base(options)
        {
        }

        // DbSet de todas las entidades del proyecto SysGym
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<PlanMembresia> PlanesMembresia { get; set; }
        public DbSet<Sucursal> Sucursales { get; set; }
        public DbSet<Suscripcion> Suscripciones { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Congelacion> Congelaciones { get; set; }
        public DbSet<Acceso> Accesos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de tablas
            modelBuilder.Entity<Rol>().ToTable("Rol");
            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Cliente>().ToTable("Cliente");
            modelBuilder.Entity<PlanMembresia>().ToTable("PlanMembresia");
            modelBuilder.Entity<Sucursal>().ToTable("Sucursal");
            modelBuilder.Entity<Suscripcion>().ToTable("Suscripcion");
            modelBuilder.Entity<Pago>().ToTable("Pago");
            modelBuilder.Entity<Congelacion>().ToTable("Congelacion");
            modelBuilder.Entity<Acceso>().ToTable("Acceso");

            // Relaciones Usuario ↔ Rol
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany()
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Usuario ↔ Suscripcion
            modelBuilder.Entity<Suscripcion>()
                .HasOne(s => s.Usuario)
                .WithMany(u => u.Suscripciones)
                .HasForeignKey(s => s.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Suscripcion ↔ Cliente
            modelBuilder.Entity<Suscripcion>()
                .HasOne(s => s.Cliente)
                .WithMany()
                .HasForeignKey(s => s.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Suscripcion ↔ PlanMembresia
            modelBuilder.Entity<Suscripcion>()
                .HasOne(s => s.PlanMembresia)
                .WithMany()
                .HasForeignKey(s => s.IdPlan)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Suscripcion ↔ Pago
            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Suscripcion)
                .WithMany(s => s.Pagos)
                .HasForeignKey(p => p.IdSuscripcion)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Suscripcion ↔ Congelacion
            modelBuilder.Entity<Congelacion>()
                .HasOne(c => c.Suscripcion)
                .WithMany(s => s.Congelaciones)
                .HasForeignKey(c => c.IdSuscripcion)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Acceso ↔ Cliente
            modelBuilder.Entity<Acceso>()
                .HasOne(a => a.Cliente)
                .WithMany()
                .HasForeignKey(a => a.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Acceso ↔ Sucursal
            modelBuilder.Entity<Acceso>()
                .HasOne(a => a.Sucursal)
                .WithMany()
                .HasForeignKey(a => a.IdSucursal)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
