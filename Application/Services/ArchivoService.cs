using BibliotecaVirtual.Application.Common;
using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;

namespace BibliotecaVirtual.Application.Services;

public class ArchivoService
{
    private readonly IArchivoRepository _archivos;
    private readonly ICarpetaRepository _carpetas;
    private readonly IUsuarioRepository _usuarios;
    private readonly string _rutaBase;

    private static readonly string[] ExtensionesPermitidas = [".pdf", ".docx", ".pptx", ".xlsx", ".mov", ".mp3", ".avi"];
    private static readonly string[] ExtensionesMedia = [".mov", ".mp3", ".avi"];
    private const long TamanioMaximoMedia = 500L * 1024 * 1024;  // 500 MB
    private const long TamanioMaximoOtros = 50L * 1024 * 1024;   // 50 MB

    public ArchivoService(
        IArchivoRepository archivos,
        ICarpetaRepository carpetas,
        IUsuarioRepository usuarios,
        IWebHostEnvironment env,
        IConfiguration config)
    {
        _archivos = archivos;
        _carpetas = carpetas;
        _usuarios = usuarios;
        _rutaBase = Path.Combine(env.ContentRootPath, config["Archivos:RutaBase"] ?? "uploads");
    }

    private async Task<bool> PuedeGestionarArchivosAsync(string operadorCorreo)
    {
        if (string.IsNullOrWhiteSpace(operadorCorreo)) return false;

        var usuario = await _usuarios.ObtenerActivoConPermisoAsync(operadorCorreo);

        if (usuario is null) return false;

        return usuario.PerfilId == 1
            || usuario.PerfilId == 2
            || (usuario.PerfilId == 3 && usuario.Permiso?.PuedeCrearArchivos == true);
    }

    public async Task<ResultadoOperacion<ArchivoResponse>> SubirArchivoAsync(
        IFormFile archivo, int carpetaId, string nombre, string descripcion, string operadorCorreo)
    {
        if (!await PuedeGestionarArchivosAsync(operadorCorreo))
            return ResultadoOperacion<ArchivoResponse>.Fallo("Sin permisos para subir archivos.");

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

        if (!ExtensionesPermitidas.Contains(extension))
            return ResultadoOperacion<ArchivoResponse>.Fallo(
                $"Extensión '{extension}' no permitida. Permitidas: {string.Join(", ", ExtensionesPermitidas)}");

        var tamanioMax = ExtensionesMedia.Contains(extension) ? TamanioMaximoMedia : TamanioMaximoOtros;
        if (archivo.Length > tamanioMax)
            return ResultadoOperacion<ArchivoResponse>.Fallo(
                $"El archivo supera el tamaño máximo de {tamanioMax / 1024 / 1024} MB para este tipo.");

        if (nombre.Length > 50)
            return ResultadoOperacion<ArchivoResponse>.Fallo("El nombre no puede superar 50 caracteres.");

        if (descripcion.Length > 500)
            return ResultadoOperacion<ArchivoResponse>.Fallo("La descripción no puede superar 500 caracteres.");

        var carpeta = await _carpetas.ObtenerActivaAsync(carpetaId);
        if (carpeta is null)
            return ResultadoOperacion<ArchivoResponse>.Fallo("La carpeta no existe o está inactiva.");

        // Guardar archivo físico
        var directorioDestino = Path.Combine(_rutaBase, carpetaId.ToString());
        Directory.CreateDirectory(directorioDestino);

        var nombreFisico = $"{Guid.NewGuid()}{extension}";
        var rutaFisica = Path.Combine(directorioDestino, nombreFisico);

        await using (var stream = new FileStream(rutaFisica, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        var entidad = new Archivo
        {
            Nombre = nombre,
            Descripcion = descripcion,
            RutaFisica = rutaFisica,
            CarpetaId = carpetaId,
            Extension = extension,
            Activo = true,
            CreadoEn = DateTime.UtcNow,
            CreadoPor = operadorCorreo
        };

        await _archivos.AgregarAsync(entidad);
        await _archivos.AgregarHistorialAsync(new HistorialArchivo
        {
            Archivo = entidad,
            UsuarioCorreo = operadorCorreo,
            Accion = "Creación",
            Fecha = DateTime.UtcNow
        });

        await _archivos.GuardarCambiosAsync();
        return ResultadoOperacion<ArchivoResponse>.Ok(Mapear(entidad));
    }

    public async Task<List<ArchivoResponse>> ListarArchivosPorCarpetaAsync(int carpetaId)
    {
        var archivos = await _archivos.ListarPorCarpetaAsync(carpetaId);
        return archivos.Select(Mapear).ToList();
    }

    public async Task<ResultadoOperacion<ArchivoResponse>> ObtenerArchivoAsync(int id)
    {
        var archivo = await _archivos.ObtenerActivoAsync(id);
        if (archivo is null)
            return ResultadoOperacion<ArchivoResponse>.Fallo("Archivo no encontrado.");

        return ResultadoOperacion<ArchivoResponse>.Ok(Mapear(archivo));
    }

    public async Task<ResultadoOperacion<(string RutaFisica, string Nombre, string Extension)>> ObtenerRutaDescargaAsync(int id)
    {
        var archivo = await _archivos.ObtenerActivoAsync(id);
        if (archivo is null)
            return ResultadoOperacion<(string, string, string)>.Fallo("Archivo no encontrado.");

        if (!File.Exists(archivo.RutaFisica))
            return ResultadoOperacion<(string, string, string)>.Fallo("El archivo físico no fue encontrado en el servidor.");

        return ResultadoOperacion<(string, string, string)>.Ok((archivo.RutaFisica, archivo.Nombre, archivo.Extension));
    }

    public async Task<ResultadoOperacion<ArchivoResponse>> EditarArchivoAsync(int id, EditarArchivoRequest request, string operadorCorreo)
    {
        if (!await PuedeGestionarArchivosAsync(operadorCorreo))
            return ResultadoOperacion<ArchivoResponse>.Fallo("Sin permisos para editar archivos.");

        if (request.Nombre.Length > 50)
            return ResultadoOperacion<ArchivoResponse>.Fallo("El nombre no puede superar 50 caracteres.");

        if (request.Descripcion.Length > 500)
            return ResultadoOperacion<ArchivoResponse>.Fallo("La descripción no puede superar 500 caracteres.");

        var archivo = await _archivos.ObtenerActivoAsync(id);
        if (archivo is null)
            return ResultadoOperacion<ArchivoResponse>.Fallo("Archivo no encontrado.");

        archivo.Nombre = request.Nombre;
        archivo.Descripcion = request.Descripcion;

        await _archivos.AgregarHistorialAsync(new HistorialArchivo
        {
            ArchivoId = id,
            UsuarioCorreo = operadorCorreo,
            Accion = "Edición",
            Fecha = DateTime.UtcNow
        });

        await _archivos.GuardarCambiosAsync();
        return ResultadoOperacion<ArchivoResponse>.Ok(Mapear(archivo));
    }

    public async Task<ResultadoOperacion> EliminarArchivoAsync(int id, string operadorCorreo)
    {
        if (!await PuedeGestionarArchivosAsync(operadorCorreo))
            return ResultadoOperacion.Fallo("Sin permisos para eliminar archivos.");

        var archivo = await _archivos.ObtenerActivoAsync(id);
        if (archivo is null)
            return ResultadoOperacion.Fallo("Archivo no encontrado.");

        archivo.Activo = false;
        archivo.EliminadoEn = DateTime.UtcNow;

        await _archivos.AgregarHistorialAsync(new HistorialArchivo
        {
            ArchivoId = id,
            UsuarioCorreo = operadorCorreo,
            Accion = "Eliminación lógica",
            Fecha = DateTime.UtcNow
        });

        await _archivos.GuardarCambiosAsync();
        return ResultadoOperacion.Ok();
    }

    public async Task<List<HistorialArchivoResponse>> ObtenerHistorialAsync()
    {
        var historial = await _archivos.ListarHistorialAsync();
        return historial.Select(h => new HistorialArchivoResponse(h.Id, h.ArchivoId, h.UsuarioCorreo, h.Accion, h.Fecha)).ToList();
    }

    private static ArchivoResponse Mapear(Archivo a) =>
        new(a.Id, a.Nombre, a.Descripcion, a.Extension, a.CarpetaId, a.Activo, a.CreadoEn, a.CreadoPor);
}
