using BibliotecaVirtual.Application.Common;
using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;

namespace BibliotecaVirtual.Application.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _usuarios;

    // Perfiles con acceso a gestión de usuarios
    private static readonly int[] PerfilesGestion = [1, 2];

    public UsuarioService(IUsuarioRepository usuarios)
    {
        _usuarios = usuarios;
    }

    private async Task<ResultadoOperacion<Usuario>> ValidarOperadorAsync(string operadorCorreo)
    {
        if (string.IsNullOrWhiteSpace(operadorCorreo))
            return ResultadoOperacion<Usuario>.Fallo("Debe indicar el correo del operador en el header X-Usuario-Email.");

        var operador = await _usuarios.ObtenerActivoAsync(operadorCorreo);

        if (operador is null)
            return ResultadoOperacion<Usuario>.Fallo("Operador no encontrado o inactivo.");

        if (!PerfilesGestion.Contains(operador.PerfilId))
            return ResultadoOperacion<Usuario>.Fallo("Sin permisos para gestionar usuarios. Se requiere perfil Administración de Biblioteca o Gerente de Universidad.");

        return ResultadoOperacion<Usuario>.Ok(operador);
    }

    public async Task<ResultadoOperacion<UsuarioResponse>> CrearUsuarioAsync(CrearUsuarioRequest request, string operadorCorreo)
    {
        var validacion = await ValidarOperadorAsync(operadorCorreo);
        if (!validacion.Exitoso) return ResultadoOperacion<UsuarioResponse>.Fallo(validacion.Error!);

        if (string.IsNullOrWhiteSpace(request.Correo))
            return ResultadoOperacion<UsuarioResponse>.Fallo("El correo es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Contrasena) || request.Contrasena.Length < 6)
            return ResultadoOperacion<UsuarioResponse>.Fallo("La contraseña debe tener al menos 6 caracteres.");

        var existente = await _usuarios.ObtenerPorCorreoAsync(request.Correo);
        if (existente is not null)
        {
            var mensaje = existente.Activo
                ? "El correo ya está registrado."
                : "El correo ya existe pero la cuenta está inactiva. Es necesario reactivarla.";
            return ResultadoOperacion<UsuarioResponse>.Fallo(mensaje);
        }

        if (!await _usuarios.ExistePerfilAsync(request.PerfilId))
            return ResultadoOperacion<UsuarioResponse>.Fallo("El perfil indicado no existe.");

        var usuario = new Usuario
        {
            Correo = request.Correo,
            NombreCompleto = request.NombreCompleto,
            NombreUsuario = request.NombreUsuario,
            Contrasena = PasswordHelper.Hash(request.Contrasena),
            PerfilId = request.PerfilId,
            Activo = true,
            CreadoEn = DateTime.UtcNow,
            CreadoPor = operadorCorreo
        };

        await _usuarios.AgregarAsync(usuario);
        await _usuarios.AgregarHistorialAsync(new HistorialUsuario
        {
            UsuarioCorreo = usuario.Correo,
            Accion = "Creación",
            RealizadoPor = operadorCorreo,
            Fecha = DateTime.UtcNow
        });

        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion<UsuarioResponse>.Ok(await MapearUsuarioAsync(usuario.Correo));
    }

    public async Task<ResultadoOperacion> InactivarUsuarioAsync(string correo, string operadorCorreo)
    {
        var validacion = await ValidarOperadorAsync(operadorCorreo);
        if (!validacion.Exitoso) return ResultadoOperacion.Fallo(validacion.Error!);

        var usuario = await _usuarios.ObtenerPorCorreoAsync(correo);
        if (usuario is null) return ResultadoOperacion.Fallo("Usuario no encontrado.");
        if (!usuario.Activo) return ResultadoOperacion.Fallo("El usuario ya está inactivo.");

        usuario.Activo = false;
        await _usuarios.AgregarHistorialAsync(new HistorialUsuario
        {
            UsuarioCorreo = correo,
            Accion = "Inactivación",
            RealizadoPor = operadorCorreo,
            Fecha = DateTime.UtcNow
        });

        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion.Ok();
    }

    public async Task<ResultadoOperacion> ReactivarUsuarioAsync(string correo, string operadorCorreo)
    {
        var validacion = await ValidarOperadorAsync(operadorCorreo);
        if (!validacion.Exitoso) return ResultadoOperacion.Fallo(validacion.Error!);

        var usuario = await _usuarios.ObtenerPorCorreoAsync(correo);
        if (usuario is null) return ResultadoOperacion.Fallo("Usuario no encontrado.");
        if (usuario.Activo) return ResultadoOperacion.Fallo("El usuario ya está activo.");

        usuario.Activo = true;
        await _usuarios.AgregarHistorialAsync(new HistorialUsuario
        {
            UsuarioCorreo = correo,
            Accion = "Reactivación",
            RealizadoPor = operadorCorreo,
            Fecha = DateTime.UtcNow
        });

        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion.Ok();
    }

    public async Task<ResultadoOperacion> AsignarPermisosAsync(string correo, AsignarPermisosRequest request, string operadorCorreo)
    {
        var validacion = await ValidarOperadorAsync(operadorCorreo);
        if (!validacion.Exitoso) return ResultadoOperacion.Fallo(validacion.Error!);

        var usuario = await _usuarios.ObtenerActivoConPermisoAsync(correo);

        if (usuario is null) return ResultadoOperacion.Fallo("Usuario no encontrado o inactivo.");

        if (usuario.PerfilId != 3)
            return ResultadoOperacion.Fallo("Solo se pueden asignar permisos a usuarios con perfil Asistente de Biblioteca.");

        if (usuario.Permiso is null)
        {
            await _usuarios.AgregarPermisoAsync(new PermisoUsuario
            {
                UsuarioCorreo = correo,
                PuedeCrearCarpetas = request.PuedeCrearCarpetas,
                PuedeCrearArchivos = request.PuedeCrearArchivos
            });
        }
        else
        {
            usuario.Permiso.PuedeCrearCarpetas = request.PuedeCrearCarpetas;
            usuario.Permiso.PuedeCrearArchivos = request.PuedeCrearArchivos;
        }

        await _usuarios.AgregarHistorialAsync(new HistorialUsuario
        {
            UsuarioCorreo = correo,
            Accion = $"Permisos actualizados: CrearCarpetas={request.PuedeCrearCarpetas}, CrearArchivos={request.PuedeCrearArchivos}",
            RealizadoPor = operadorCorreo,
            Fecha = DateTime.UtcNow
        });

        await _usuarios.GuardarCambiosAsync();
        return ResultadoOperacion.Ok();
    }

    public async Task<List<UsuarioResponse>> ListarUsuariosAsync()
    {
        var usuarios = await _usuarios.ListarTodosConPerfilYPermisoAsync();
        return usuarios.Select(MapearUsuario).ToList();
    }

    public async Task<List<HistorialUsuarioResponse>> ObtenerHistorialAsync()
    {
        var historial = await _usuarios.ListarHistorialAsync();
        return historial.Select(h => new HistorialUsuarioResponse(h.Id, h.UsuarioCorreo, h.Accion, h.RealizadoPor, h.Fecha)).ToList();
    }

    private async Task<UsuarioResponse> MapearUsuarioAsync(string correo)
    {
        var u = await _usuarios.ObtenerConPerfilYPermisoAsync(correo);
        return MapearUsuario(u!);
    }

    private static UsuarioResponse MapearUsuario(Usuario u) =>
        new(
            u.Correo,
            u.NombreCompleto,
            u.NombreUsuario,
            u.Perfil.Nombre,
            u.Activo,
            u.CreadoEn,
            u.Permiso is null ? null : new PermisoUsuarioResponse(u.Permiso.PuedeCrearCarpetas, u.Permiso.PuedeCrearArchivos)
        );
}
