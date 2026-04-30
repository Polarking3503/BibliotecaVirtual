using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerActivoAsync(string correo);
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);
    Task<Usuario?> ObtenerActivoConPermisoAsync(string correo);
    Task<Usuario?> ObtenerConPerfilYPermisoAsync(string correo);
    Task<List<Usuario>> ListarTodosConPerfilYPermisoAsync();
    Task<List<HistorialUsuario>> ListarHistorialAsync();
    Task<bool> ExistePerfilAsync(int perfilId);
    Task AgregarAsync(Usuario usuario);
    Task AgregarHistorialAsync(HistorialUsuario historial);
    Task AgregarPermisoAsync(PermisoUsuario permiso);
    Task GuardarCambiosAsync();
}
