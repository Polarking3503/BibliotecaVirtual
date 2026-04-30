using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Pages;

public class CarpetasModel : PageModel
{
    private readonly CarpetaService _service;
    private readonly BibliotecaDbContext _db;

    public CarpetasModel(CarpetaService service, BibliotecaDbContext db)
    {
        _service = service;
        _db = db;
    }

    public List<CarpetaResponse> CarpetasRaiz { get; set; } = [];
    public List<BancoResponse> Bancos { get; set; } = [];
    public string? Mensaje { get; set; }
    public bool MensajeError { get; set; }
    public bool PuedeCrear { get; set; }

    public async Task OnGetAsync()
    {
        await CargarAsync(0);
    }

    public async Task<IActionResult> OnPostCrearAsync(
        [FromForm] string nombre,
        [FromForm] int? carpetaPadreId,
        [FromForm] int? bancoId)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.CrearCarpetaAsync(
            new CrearCarpetaRequest(nombre, carpetaPadreId == 0 ? null : carpetaPadreId,
                                    bancoId == 0 ? null : bancoId), operador);
        Mensaje = resultado.Exitoso ? "Carpeta creada correctamente." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync(0);
        return Page();
    }

    private async Task CargarAsync(int carpetaId)
    {
        CarpetasRaiz = await _service.ListarCarpetasRaizAsync();
        Bancos = await _service.ListarBancosAsync();

        var email = Request.Cookies["operadorEmail"] ?? string.Empty;
        var usuario = await _db.Usuarios
            .Include(u => u.Permiso)
            .FirstOrDefaultAsync(u => u.Correo == email && u.Activo);
        PuedeCrear = usuario is not null &&
            (usuario.PerfilId == 1 || usuario.PerfilId == 2 ||
             (usuario.PerfilId == 3 && usuario.Permiso?.PuedeCrearCarpetas == true));
    }
}
