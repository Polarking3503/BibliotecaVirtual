using BibliotecaVirtual.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Data;

public class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

    public DbSet<Perfil> Perfiles => Set<Perfil>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<PermisoUsuario> PermisosUsuario => Set<PermisoUsuario>();
    public DbSet<HistorialUsuario> HistorialUsuarios => Set<HistorialUsuario>();
    public DbSet<Banco> Bancos => Set<Banco>();
    public DbSet<Carpeta> Carpetas => Set<Carpeta>();
    public DbSet<Archivo> Archivos => Set<Archivo>();
    public DbSet<HistorialArchivo> HistorialArchivos => Set<HistorialArchivo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Usuario: PK es el correo
        modelBuilder.Entity<Usuario>().HasKey(u => u.Correo);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Perfil)
            .WithMany(p => p.Usuarios)
            .HasForeignKey(u => u.PerfilId);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Permiso)
            .WithOne(p => p.Usuario)
            .HasForeignKey<PermisoUsuario>(p => p.UsuarioCorreo);

        modelBuilder.Entity<HistorialUsuario>()
            .HasOne(h => h.Usuario)
            .WithMany(u => u.Historial)
            .HasForeignKey(h => h.UsuarioCorreo);

        // Carpeta: auto-referencia
        modelBuilder.Entity<Carpeta>()
            .HasOne(c => c.CarpetaPadre)
            .WithMany(c => c.SubCarpetas)
            .HasForeignKey(c => c.CarpetaPadreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Carpeta>()
            .HasOne(c => c.Banco)
            .WithMany(b => b.Carpetas)
            .HasForeignKey(c => c.BancoId);

        // Archivo
        modelBuilder.Entity<Archivo>()
            .Property(a => a.Nombre)
            .HasMaxLength(50);

        modelBuilder.Entity<Archivo>()
            .Property(a => a.Descripcion)
            .HasMaxLength(500);

        modelBuilder.Entity<Archivo>()
            .HasOne(a => a.Carpeta)
            .WithMany(c => c.Archivos)
            .HasForeignKey(a => a.CarpetaId);

        modelBuilder.Entity<HistorialArchivo>()
            .HasOne(h => h.Archivo)
            .WithMany(a => a.Historial)
            .HasForeignKey(h => h.ArchivoId);

        // Seed: Perfiles
        modelBuilder.Entity<Perfil>().HasData(
            new Perfil { Id = 1, Nombre = "Administración de Biblioteca" },
            new Perfil { Id = 2, Nombre = "Gerente de Universidad" },
            new Perfil { Id = 3, Nombre = "Asistente de Biblioteca" },
            new Perfil { Id = 4, Nombre = "Empleado" }
        );

        // Seed: Usuario administrador inicial
        modelBuilder.Entity<Usuario>().HasData(new
        {
            Correo = "admin@biblioteca.com",
            NombreCompleto = "Administrador",
            NombreUsuario = "admin",
            PerfilId = 1,
            Activo = true,
            CreadoEn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            CreadoPor = "sistema"
        });

        // Seed: Bancos
        modelBuilder.Entity<Banco>().HasData(
            new Banco { Id = 1, Nombre = "Banco A" },
            new Banco { Id = 2, Nombre = "Banco B" }
        );

        // Seed: Carpetas iniciales del sistema
        modelBuilder.Entity<Carpeta>().HasData(
            new { Id = 1, Nombre = "Banco A", BancoId = (int?)1, CarpetaPadreId = (int?)null, EsSistema = true, Activo = true },
            new { Id = 2, Nombre = "Banco B", BancoId = (int?)2, CarpetaPadreId = (int?)null, EsSistema = true, Activo = true },
            new { Id = 3, Nombre = "Capacitaciones", BancoId = (int?)null, CarpetaPadreId = (int?)null, EsSistema = true, Activo = true },
            new { Id = 4, Nombre = "Comunicados", BancoId = (int?)null, CarpetaPadreId = (int?)null, EsSistema = true, Activo = true },
            new { Id = 5, Nombre = "Avisos", BancoId = (int?)null, CarpetaPadreId = (int?)null, EsSistema = true, Activo = true }
        );
    }
}
