using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaVirtual.Controllers;

[ApiController]
[Route("api/carpetas")]
public class CarpetasController : ControllerBase
{
    private readonly CarpetaService _service;

    public CarpetasController(CarpetaService service) => _service = service;

    private string Operador => HttpContext.Request.Headers["X-Usuario-Email"].FirstOrDefault() ?? string.Empty;

    /// <summary>
    /// Lista las carpetas raíz (sin carpeta padre).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListarRaiz() =>
        Ok(await _service.ListarCarpetasRaizAsync());

    /// <summary>
    /// Lista las subcarpetas inmediatas de una carpeta.
    /// </summary>
    [HttpGet("{id:int}/hijos")]
    public async Task<IActionResult> ListarHijos(int id)
    {
        var resultado = await _service.ListarSubCarpetasAsync(id);
        if (!resultado.Exitoso) return NotFound(new { error = resultado.Error });
        return Ok(resultado.Dato);
    }

    /// <summary>
    /// Crea una nueva carpeta o subcarpeta.
    /// Requiere perfil Administración de Biblioteca, Gerente de Universidad, o Asistente con permiso.
    /// Header: X-Usuario-Email con el correo del operador.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearCarpetaRequest request)
    {
        var resultado = await _service.CrearCarpetaAsync(request, Operador);
        if (!resultado.Exitoso) return BadRequest(new { error = resultado.Error });
        return Created(string.Empty, resultado.Dato);
    }

    /// <summary>
    /// Lista los bancos registrados en el sistema.
    /// </summary>
    [HttpGet("bancos")]
    public async Task<IActionResult> ListarBancos() =>
        Ok(await _service.ListarBancosAsync());
}
