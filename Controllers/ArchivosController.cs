using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.Controllers;

[ApiController]
[Route("api/archivos")]
public class ArchivosController : ControllerBase
{
    private readonly ArchivoService _service;

    public ArchivosController(ArchivoService service) => _service = service;

    private string Operador => HttpContext.Request.Headers["X-Usuario-Email"].FirstOrDefault() ?? string.Empty;

    /// <summary>
    /// Lista los archivos activos de una carpeta.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListarPorCarpeta([FromQuery] int carpetaId) =>
        Ok(await _service.ListarArchivosPorCarpetaAsync(carpetaId));

    /// <summary>
    /// Obtiene los metadatos de un archivo específico.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var resultado = await _service.ObtenerArchivoAsync(id);
        if (!resultado.Exitoso) return NotFound(new { error = resultado.Error });
        return Ok(resultado.Dato);
    }

    /// <summary>
    /// Descarga el archivo físico. Disponible para todos los usuarios.
    /// </summary>
    [HttpGet("{id:int}/descargar")]
    public async Task<IActionResult> Descargar(int id)
    {
        var resultado = await _service.ObtenerRutaDescargaAsync(id);
        if (!resultado.Exitoso) return NotFound(new { error = resultado.Error });

        var (rutaFisica, nombre, extension) = resultado.Dato;
        var contentType = ResolverContentType(extension);
        var stream = new FileStream(rutaFisica, FileMode.Open, FileAccess.Read, FileShare.Read);
        return File(stream, contentType, nombre + extension);
    }

    /// <summary>
    /// Sube un archivo a una carpeta. Tipos permitidos: .pdf .docx .pptx .xlsx .mov .mp3 .avi.
    /// Requiere perfil Administración de Biblioteca, Gerente de Universidad, o Asistente con permiso.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Subir([FromForm] SubirArchivoForm form)
    {
        var resultado = await _service.SubirArchivoAsync(form.Archivo, form.CarpetaId, form.Nombre, form.Descripcion, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return Created($"/api/archivos/{resultado.Dato!.Id}", resultado.Dato);
    }

    /// <summary>
    /// Edita el nombre y descripción de un archivo.
    /// Requiere perfil Administración de Biblioteca, Gerente de Universidad, o Asistente con permiso.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Editar(int id, [FromBody] EditarArchivoRequest request)
    {
        var resultado = await _service.EditarArchivoAsync(id, request, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return Ok(resultado.Dato);
    }

    /// <summary>
    /// Eliminación lógica del archivo. El archivo físico se elimina automáticamente después de 2 minutos (prueba) / 6 meses (producción).
    /// Requiere perfil Administración de Biblioteca, Gerente de Universidad, o Asistente con permiso.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var resultado = await _service.EliminarArchivoAsync(id, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return NoContent();
    }

    /// <summary>
    /// Obtiene el historial de acciones realizadas sobre archivos.
    /// </summary>
    [HttpGet("historial")]
    public async Task<IActionResult> Historial() =>
        Ok(await _service.ObtenerHistorialAsync());

    private static string ResolverContentType(string extension) => extension switch
    {
        ".pdf"  => "application/pdf",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".mov"  => "video/quicktime",
        ".mp3"  => "audio/mpeg",
        ".avi"  => "video/x-msvideo",
        _       => "application/octet-stream"
    };
}
