using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _service;

    public UsuariosController(UsuarioService service) => _service = service;

    private string Operador => HttpContext.Request.Headers["X-Usuario-Email"].FirstOrDefault() ?? string.Empty;

    /// <summary>
    /// Lista todos los usuarios registrados.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Listar() =>
        Ok(await _service.ListarUsuariosAsync());

    /// <summary>
    /// Crea un nuevo usuario. Requiere perfil Administración de Biblioteca o Gerente de Universidad.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioRequest request)
    {
        var resultado = await _service.CrearUsuarioAsync(request, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return Created(string.Empty, resultado.Dato);
    }

    /// <summary>
    /// Inactiva un usuario existente. Requiere perfil Administración de Biblioteca o Gerente de Universidad.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPatch("{correo}/inactivar")]
    public async Task<IActionResult> Inactivar(string correo)
    {
        var resultado = await _service.InactivarUsuarioAsync(correo, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return NoContent();
    }

    /// <summary>
    /// Reactiva un usuario inactivo. Requiere perfil Administración de Biblioteca o Gerente de Universidad.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPost("{correo}/reactivar")]
    public async Task<IActionResult> Reactivar(string correo)
    {
        var resultado = await _service.ReactivarUsuarioAsync(correo, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return NoContent();
    }

    /// <summary>
    /// Asigna permisos de crear carpetas/archivos a un Asistente de Biblioteca.
    /// Requiere perfil Administración de Biblioteca o Gerente de Universidad.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPost("{correo}/permisos")]
    public async Task<IActionResult> AsignarPermisos(string correo, [FromBody] AsignarPermisosRequest request)
    {
        var resultado = await _service.AsignarPermisosAsync(correo, request, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return NoContent();
    }

    /// <summary>
    /// Obtiene el historial de acciones realizadas sobre usuarios.
    /// </summary>
    [HttpGet("historial")]
    public async Task<IActionResult> Historial() =>
        Ok(await _service.ObtenerHistorialAsync());
}
