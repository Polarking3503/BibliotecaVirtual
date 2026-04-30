using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly BibliotecaDbContext _db;

    public UsuarioRepository(BibliotecaDbContext db)
    {
        _db = db;
    }

    public Task<Usuario?> ObtenerActivoAsync(string correo) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo && u.Activo);

    public Task<Usuario?> ObtenerPorCorreoAsync(string correo) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);

    public Task<Usuario?> ObtenerActivoConPermisoAsync(string correo) =>
        _db.Usuarios
            .Include(u => u.Permiso)
            .FirstOrDefaultAsync(u => u.Correo == correo && u.Activo);

    public Task<Usuario?> ObtenerConPerfilYPermisoAsync(string correo) =>
        _db.Usuarios
            .Include(u => u.Perfil)
            .Include(u => u.Permiso)
            .FirstOrDefaultAsync(u => u.Correo == correo);

    public Task<List<Usuario>> ListarTodosConPerfilYPermisoAsync() =>
        _db.Usuarios
            .Include(u => u.Perfil)
            .Include(u => u.Permiso)
            .ToListAsync();

    public Task<List<HistorialUsuario>> ListarHistorialAsync() =>
        _db.HistorialUsuarios
            .OrderByDescending(h => h.Fecha)
            .ToListAsync();

    public Task<bool> ExistePerfilAsync(int perfilId) =>
        _db.Perfiles.AnyAsync(p => p.Id == perfilId);

    public Task AgregarAsync(Usuario usuario)
    {
        _db.Usuarios.Add(usuario);
        return Task.CompletedTask;
    }

    public Task AgregarHistorialAsync(HistorialUsuario historial)
    {
        _db.HistorialUsuarios.Add(historial);
        return Task.CompletedTask;
    }

    public Task AgregarPermisoAsync(PermisoUsuario permiso)
    {
        _db.PermisosUsuario.Add(permiso);
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
