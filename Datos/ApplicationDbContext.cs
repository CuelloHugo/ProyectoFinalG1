using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System; // Necesario para DateTime
using System.Linq; // Necesario para SelectMany en el bucle
using Datos; // ensure Pago type resolved

namespace Datos
{
    // El DbContext está correctamente configurado usando int como tipo para la PK
    public class ApplicationDbContext : IdentityDbContext<Usuario, Rol, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<CuentaBancaria> CuentasBancarias { get; set; }
        public DbSet<CarteraVirtual> CarterasVirtuales { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }
        public DbSet<ProductoPrestamo> ProductosPrestamos { get; set; }
        public DbSet<Cuota> Cuotas { get; set; }
        public DbSet<FondoGlobal> FondoGlobal { get; set; }
        public DbSet<Documento> Documentos { get; set; }
        public DbSet<Transferencia> Transferencias { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<TicketSoporte> TicketsSoporte { get; set; }
        public DbSet<MensajeSoporte> MensajesSoporte { get; set; }
        public DbSet<AuditoriaProducto> AuditoriasProductos { get; set; }
        public DbSet<Pago> Pagos { get; set; } // Nueva colección para la entidad Pago

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------------------------------------------------------------------
            // NOMBRES DE TABLAS DE IDENTITY
            // ----------------------------------------------------------------------

            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Rol>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UsuarioRoles");
            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UsuarioClaims");
            modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UsuarioLogins");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RolClaims");
            modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UsuarioTokens");

            // ----------------------------------------------------------------------
            // 💰 CONFIGURACIÓN DE RELACIONES (FLUENT API)
            // ----------------------------------------------------------------------

            // 1. Relación Usuario <-> CarteraVirtual (One-to-One)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.CarteraVirtual)
                .WithOne(cv => cv.Usuario)
                .HasForeignKey<CarteraVirtual>(cv => cv.UsuarioId)
                .IsRequired();

            // 2. Relaciones de la Entidad Prestamo
            modelBuilder.Entity<Prestamo>()
                // Cliente que solicita (Many-to-One)
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Prestamos)
                .HasForeignKey(p => p.UsuarioId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prestamo>()
                // Analista que aprueba (Many-to-One, Opcional)
                .HasOne(p => p.Analista)
                .WithMany(u => u.PrestamosAnalizados)
                .HasForeignKey(p => p.AnalistaId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict); // Evita eliminación en cascada de Usuarios

            modelBuilder.Entity<Prestamo>()
                // Producto Préstamo (Many-to-One)
                .HasOne(p => p.ProductoPrestamo)
                .WithMany(pp => pp.Prestamos)
                .HasForeignKey(p => p.ProductoPrestamoId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones Prestamo <-> Cuota / Documento 
            modelBuilder.Entity<Prestamo>()
                .HasMany(p => p.Cuotas)
                .WithOne(c => c.Prestamo)
                .HasForeignKey(c => c.PrestamoId);

            modelBuilder.Entity<Prestamo>()
                .HasMany(p => p.Documentos)
                .WithOne(d => d.Prestamo)
                .HasForeignKey(d => d.PrestamoId);

            // 3. Relaciones de la Entidad Transferencia (Se configuran las 4 FKs obligatorias/opcionales)

            // Origen: Cuenta Bancaria
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CuentaOrigen)
                .WithMany(c => c.TransferenciasEnviadas)
                .HasForeignKey(t => t.CuentaBancariaOrigenId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Destino: Cuenta Bancaria
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CuentaDestino)
                .WithMany(c => c.TransferenciasRecibidas)
                .HasForeignKey(t => t.CuentaBancariaDestinoId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Origen: Cartera Virtual
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CarteraVirtualOrigen)
                .WithMany(cv => cv.TransferenciasEnviadas)
                .HasForeignKey(t => t.CarteraVirtualOrigenId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Destino: Cartera Virtual
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.CarteraVirtualDestino)
                .WithMany(cv => cv.TransferenciasRecibidas)
                .HasForeignKey(t => t.CarteraVirtualDestinoId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. Relación Usuario <-> Notificaciones (One-to-Many)
            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Notificaciones)
                .WithOne(n => n.Usuario)
                .HasForeignKey(n => n.UsuarioId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict); // Evita eliminar notificaciones si se borra el usuario

            // ----------------------------------------------------------------------
            // 6️⃣ Relaciones de TicketSoporte y MensajeSoporte
            // ----------------------------------------------------------------------

            // Cliente (Usuario) → Tickets creados (One-to-Many)
            modelBuilder.Entity<TicketSoporte>()
                .HasOne(t => t.Cliente)
                .WithMany(u => u.TicketsSoporteCreados)
                .HasForeignKey(t => t.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket → Mensajes (One-to-Many)
            modelBuilder.Entity<TicketSoporte>()
                .HasMany(t => t.Mensajes)
                .WithOne(m => m.Ticket)
                .HasForeignKey(m => m.TicketSoporteId)
                .OnDelete(DeleteBehavior.Cascade);

            // Usuario → Mensajes enviados (One-to-Many)
            modelBuilder.Entity<MensajeSoporte>()
                .HasOne(m => m.Usuario)
                .WithMany(u => u.MensajesSoporteEnviados)
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. Configuración de precisión decimal (Asegura consistencia en BDD)
            modelBuilder.Entity<Transferencia>()
                .Property(t => t.Monto)
                .HasColumnType("decimal(18, 2)");
            modelBuilder.Entity<CuentaBancaria>()
                .Property(c => c.Saldo)
                .HasColumnType("decimal(18, 2)");
            modelBuilder.Entity<CarteraVirtual>()
                .Property(cv => cv.Saldo)
                .HasColumnType("decimal(18, 2)");
            modelBuilder.Entity<Usuario>()
                .Property(u => u.Sueldo)
                .HasColumnType("decimal(18, 2)");
            modelBuilder.Entity<FondoGlobal>()
                .Property(fg => fg.SaldoActual)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.Monto)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.TasaInteres)
                .HasColumnType("decimal(18, 4)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.TasaMora)
                .HasColumnType("decimal(18, 4)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.PenalidadPagoAnticipado)
                .HasColumnType("decimal(18, 4)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.GananciaTotal)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.ValorCuotaBase)
                .HasColumnType("decimal(18, 2)");

            // Configuración de precisión para Prestamo
            modelBuilder.Entity<Prestamo>()
                .Property(p => p.MontoSolicitado)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Prestamo>()
                .Property(p => p.MontoAprobado)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Prestamo>()
                .Property(p => p.GananciaTotalFija)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Prestamo>()
                .Property(p => p.TasaInteresAplicada)
                .HasColumnType("decimal(18, 4)");

            modelBuilder.Entity<Prestamo>()
                .Property(p => p.SaldoPendiente)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Prestamo>()
                .Property(p => p.GananciaPendiente)
                .HasColumnType("decimal(18, 2)");

            // Configuración de precisión para ProductoPrestamo (campos faltantes)
            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.MontoMinimo)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<ProductoPrestamo>()
                .Property(p => p.MontoMaximo)
                .HasColumnType("decimal(18, 2)");

            // Configuración de precisión para Cuota
            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoPrincipal)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoInteres)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoTotal)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.AbonoCapital)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoMora)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoMoraAcumulada)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MoraAcumulada)
                .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Cuota>()
                .Property(c => c.MontoPagado)
                .HasColumnType("decimal(18, 2)");

            // ----------------------------------------------------------------------
            // 🌿 SEEDING DE DATOS (Necesario para iniciar el sistema)
            // ----------------------------------------------------------------------

            // 🔹 SEED ROLES (CRÍTICO: Deben existir antes de crear usuarios con esos roles)
            modelBuilder.Entity<Rol>().HasData(
                new Rol
                {
                    Id = 1,
                    Name = "SuperAdmin",
                    NormalizedName = "SUPERADMIN",
                    Descripcion = "Administrador total del sistema, con acceso a configuraciones de productos y finanzas."
                },
                new Rol
                {
                    Id = 2,
                    Name = "Analista",
                    NormalizedName = "ANALISTA",
                    Descripcion = "Personal encargado de revisar, aprobar y rechazar solicitudes de préstamos."
                },
                new Rol
                {
                    Id = 3,
                    Name = "Cliente",
                    NormalizedName = "CLIENTE",
                    Descripcion = "Usuario estándar que puede solicitar préstamos, realizar pagos y administrar su cartera virtual."
                }
            );

            // 🔹 SEED FONDO GLOBAL (CRÍTICO: El capital debe estar inicializado)
            // Se asume que el Fondo Global es un registro único (SINGLETON)
            modelBuilder.Entity<FondoGlobal>().HasData(
                new FondoGlobal
                {
                    Id = 1,
                    SaldoActual = 400000.00m,
                    FechaUltimaActualizacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Configurar DeleteBehavior.Restrict para evitar eliminaciones en cascada
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                // Solo se aplica si el comportamiento es Cascade (por defecto en muchas relaciones)
                if (relationship.DeleteBehavior == DeleteBehavior.Cascade)
                {
                    relationship.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }
        }
    }
}


