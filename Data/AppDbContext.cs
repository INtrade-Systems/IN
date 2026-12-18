using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Evaluacion> Evaluaciones => Set<Evaluacion>();
    public DbSet<SalidaPersonal> Salidas => Set<SalidaPersonal>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
    public DbSet<Aviso> Avisos => Set<Aviso>();
    public DbSet<RegistroPendiente> RegistrosPendientes => Set<RegistroPendiente>();
    public DbSet<FormatoRegistro> FormatosRegistro => Set<FormatoRegistro>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Evaluacion>(e =>
        {
            e.ToTable("Evaluacion");
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.SueldoActual).HasPrecision(18, 2);
            e.Property(x => x.IncrementoPct).HasPrecision(9, 2);
            e.Property(x => x.MontoPropuesto).HasPrecision(18, 2);
            e.Property(x => x.IncrementoAutorizado).HasPrecision(9, 2);
            e.HasMany(x => x.Factores).WithOne().HasForeignKey("EvaluacionId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Objetivos).WithOne().HasForeignKey("EvaluacionId").OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Estado).HasMaxLength(20).HasDefaultValue("Borrador");
            e.Property(x => x.TotalFinal).HasPrecision(9, 2);
            e.Property(x => x.NuevoSueldoFinal).HasPrecision(18, 2);
            e.Property(x => x.ClasificacionFinal).HasMaxLength(40);
            e.Property(x => x.PeriodoDesdeFinal).HasColumnType("date");
            e.Property(x => x.PeriodoHastaFinal).HasColumnType("date");
            e.HasMany(x => x.Archivos).WithOne().HasForeignKey("EvaluacionId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Firmas).WithOne().HasForeignKey("EvaluacionId").OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.EmpleadoId);
        });
        mb.Entity<Factor>(f => { f.ToTable("EvaluacionFactor"); f.Property(x => x.Peso).HasPrecision(5, 2); });
        mb.Entity<Objetivo>().ToTable("EvaluacionObjetivo");
        mb.Entity<Firma>().ToTable("EvaluacionFirma");
        mb.Entity<Archivo>().ToTable("EvaluacionArchivo");
        mb.Entity<FormatoRegistro>(e =>
        {
            e.ToTable("FormatoRegistro");
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.Colaborador).HasMaxLength(200);
            e.Property(x => x.Periodo).HasMaxLength(100);
            e.HasIndex(x => new { x.Tipo, x.UsuarioId });
            e.HasIndex(x => x.EmpleadoId);
            e.Property(x => x.Estado).HasMaxLength(20).HasDefaultValue(EstadosFormato.EnProceso);
            e.Ignore(x => x.Terminado);
        });

        mb.Entity<RegistroPendiente>(e =>
        {
            e.ToTable("RegistroPendiente");
            e.Property(x => x.Correo).HasMaxLength(200);
            e.HasIndex(x => x.Correo).IsUnique();
            e.Property(x => x.Nombre).HasMaxLength(200);
            e.Property(x => x.AreaPuesto).HasMaxLength(200);
            e.Property(x => x.PasswordHash).HasMaxLength(300);
            e.Property(x => x.CodigoHash).HasMaxLength(300);
        });

        mb.Entity<Usuario>(e =>
        {
            e.ToTable("Usuario");
            e.Property(x => x.Correo).HasMaxLength(200);
            e.HasIndex(x => x.Correo).IsUnique();
            e.Property(x => x.Nombre).HasMaxLength(200);
            e.Property(x => x.AreaPuesto).HasMaxLength(200);
            e.Property(x => x.Rol).HasMaxLength(20);
            e.Property(x => x.PasswordHash).HasMaxLength(300);
        });
        mb.Entity<Notificacion>(e =>
        {
            e.ToTable("Notificacion");
            e.Property(x => x.Titulo).HasMaxLength(200);
            e.Property(x => x.Mensaje).HasMaxLength(1000);
            e.Property(x => x.Enlace).HasMaxLength(300);
            e.HasIndex(x => new { x.UsuarioId, x.Leida });
        });
        mb.Entity<Aviso>(e =>
        {
            e.ToTable("Aviso");
            e.Property(x => x.Titulo).HasMaxLength(200);
            e.Property(x => x.Texto).HasMaxLength(2000);
            e.Property(x => x.AutorNombre).HasMaxLength(200);
        });
        mb.Entity<SalidaPersonal>(e =>
        {
            e.ToTable("SalidaPersonal");
            e.Property(x => x.Fecha).HasColumnType("date");
            e.Property(x => x.HoraSalida).HasColumnType("time(0)");
            e.Property(x => x.HoraRegreso).HasColumnType("time(0)");
            e.Property(x => x.HoraEstimadaRegreso).HasColumnType("time(0)");
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.EstatusSolicitud).HasMaxLength(20).HasDefaultValue("Aprobada");
            e.Property(x => x.AprobadorRol).HasMaxLength(20);
            e.HasIndex(x => new { x.EstatusSolicitud, x.AprobadorRol });
            e.Property(x => x.Colaborador).HasMaxLength(200);
            e.Property(x => x.AreaPuesto).HasMaxLength(200);
            e.Property(x => x.Motivo).HasMaxLength(100);
            e.Property(x => x.Detalle).HasMaxLength(300);
            e.Property(x => x.Observaciones).HasMaxLength(500);
        });
    }
}
