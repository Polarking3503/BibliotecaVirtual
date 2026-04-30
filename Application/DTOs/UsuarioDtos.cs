namespace BibliotecaVirtual.Application.DTOs;

public record CrearUsuarioRequest(
    string NombreCompleto,
    string NombreUsuario,
    string Correo,
    int PerfilId,
    string Contrasena);

public record UsuarioResponse(
    string Correo,
    string NombreCompleto,
    string NombreUsuario,
    string Perfil,
    bool Activo,
    DateTime CreadoEn,
    PermisoUsuarioResponse? Permiso);

public record PermisoUsuarioResponse(
    bool PuedeCrearCarpetas,
    bool PuedeCrearArchivos);

public record AsignarPermisosRequest(
    bool PuedeCrearCarpetas,
    bool PuedeCrearArchivos);

public record HistorialUsuarioResponse(
    int Id,
    string UsuarioCorreo,
    string Accion,
    string RealizadoPor,
    DateTime Fecha);
