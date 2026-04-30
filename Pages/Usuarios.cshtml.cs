using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Pages;

public class UsuariosModel : PageModel
{
    private readonly UsuarioService _service;
    private readonly BibliotecaDbContext _db;

    public UsuariosModel(UsuarioService service, BibliotecaDbContext db)
    {
        _service = service;
        _db = db;
    }

    public List<UsuarioResponse> Usuarios { get; set; } = [];
    public List<(int Id, string Nombre)> Perfiles { get; set; } = [];
    public List<HistorialUsuarioResponse> Historial { get; set; } = [];
    public string? Mensaje { get; set; }
    public bool MensajeError { get; set; }
    public bool PuedeGestionar { get; set; }   // Admin o Gerente

    public async Task<IActionResult> OnGetAsync()
    {
        var email = Request.Cookies["operadorEmail"] ?? string.Empty;
        var operador = await _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == email && u.Activo);
        if (operador is null || (operador.PerfilId != 1 && operador.PerfilId != 2))
            return RedirectToPage("/Index");

        await CargarAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCrearAsync(
        [FromForm] string nombreCompleto,
        [FromForm] string nombreUsuario,
        [FromForm] string correo,
        [FromForm] int perfilId,
        [FromForm] string contrasena)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.CrearUsuarioAsync(
            new CrearUsuarioRequest(nombreCompleto, nombreUsuario, correo, perfilId, contrasena), operador);

        Mensaje = resultado.Exitoso ? "Usuario creado correctamente." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostInactivarAsync([FromForm] string correo)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.InactivarUsuarioAsync(correo, operador);
        Mensaje = resultado.Exitoso ? "Usuario inactivado." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostReactivarAsync([FromForm] string correo)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.ReactivarUsuarioAsync(correo, operador);
        Mensaje = resultado.Exitoso ? "Usuario reactivado." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostPermisosAsync(
        [FromForm] string correo,
        [FromForm] bool puedeCrearCarpetas,
        [FromForm] bool puedeCrearArchivos)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.AsignarPermisosAsync(correo,
            new AsignarPermisosRequest(puedeCrearCarpetas, puedeCrearArchivos), operador);
        Mensaje = resultado.Exitoso ? "Permisos actualizados." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync();
        return Page();
    }

    private async Task CargarAsync()
    {
        Usuarios = await _service.ListarUsuariosAsync();
        Perfiles = await _db.Perfiles.Select(p => new ValueTuple<int, string>(p.Id, p.Nombre)).ToListAsync();
        Historial = await _service.ObtenerHistorialAsync();

        var operadorCorreo = Request.Cookies["operadorEmail"] ?? string.Empty;
        var operador = await _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == operadorCorreo && u.Activo);
        PuedeGestionar = operador is not null && (operador.PerfilId == 1 || operador.PerfilId == 2);
    }
}
