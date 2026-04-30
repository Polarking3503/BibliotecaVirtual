using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Application.Services;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Pages;

public class ArchivosModel : PageModel
{
    private readonly ArchivoService _service;
    private readonly CarpetaService _carpetaService;
    private readonly BibliotecaDbContext _db;

    public ArchivosModel(ArchivoService service, CarpetaService carpetaService, BibliotecaDbContext db)
    {
        _service = service;
        _carpetaService = carpetaService;
        _db = db;
    }

    public List<CarpetaResponse> CarpetasRaiz { get; set; } = [];
    public List<(CarpetaResponse Carpeta, int Nivel)> JerarquiaCarpetas { get; set; } = [];
    public List<ArchivoResponse> Archivos { get; set; } = [];
    public List<HistorialArchivoResponse> Historial { get; set; } = [];
    public int CarpetaSeleccionada { get; set; }
    public string NombreCarpetaSeleccionada { get; set; } = string.Empty;
    public string? Mensaje { get; set; }
    public bool MensajeError { get; set; }
    public bool PuedeSubir { get; set; }
    public bool PuedeEliminarEditar { get; set; }

    public async Task OnGetAsync(int carpetaId = 0)
    {
        await CargarAsync(carpetaId);
    }

    public async Task<IActionResult> OnPostSubirAsync(
        [FromForm] IFormFile archivo,
        [FromForm] int carpetaId,
        [FromForm] string nombre,
        [FromForm] string descripcion)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.SubirArchivoAsync(archivo, carpetaId, nombre, descripcion, operador);
        Mensaje = resultado.Exitoso ? "Archivo subido correctamente." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync(carpetaId);
        return Page();
    }

    public async Task<IActionResult> OnPostEliminarAsync([FromForm] int id, [FromForm] int carpetaId)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.EliminarArchivoAsync(id, operador);
        Mensaje = resultado.Exitoso ? "Archivo eliminado (se borrará físicamente en 2 minutos)." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync(carpetaId);
        return Page();
    }

    public async Task<IActionResult> OnPostEditarAsync(
        [FromForm] int id,
        [FromForm] int carpetaId,
        [FromForm] string nombre,
        [FromForm] string descripcion)
    {
        var operador = Request.Cookies["operadorEmail"] ?? string.Empty;
        var resultado = await _service.EditarArchivoAsync(id, new EditarArchivoRequest(nombre, descripcion), operador);
        Mensaje = resultado.Exitoso ? "Archivo actualizado." : resultado.Error;
        MensajeError = !resultado.Exitoso;
        await CargarAsync(carpetaId);
        return Page();
    }

    private async Task CargarAsync(int carpetaId)
    {
        CarpetaSeleccionada = carpetaId;
        CarpetasRaiz = await _carpetaService.ListarCarpetasRaizAsync();

        var todas = await _db.Carpetas
            .Where(c => c.Activo)
            .Select(c => new CarpetaResponse(c.Id, c.Nombre, c.CarpetaPadreId, c.BancoId, c.EsSistema, c.Activo))
            .ToListAsync();
        JerarquiaCarpetas = OrdenarJerarquico(todas, null, 0);

        if (carpetaId > 0)
        {
            var carpeta = JerarquiaCarpetas.FirstOrDefault(x => x.Carpeta.Id == carpetaId);
            NombreCarpetaSeleccionada = carpeta.Carpeta?.Nombre ?? string.Empty;
            Archivos = await _service.ListarArchivosPorCarpetaAsync(carpetaId);
        }
        Historial = await _service.ObtenerHistorialAsync();

        var email = Request.Cookies["operadorEmail"] ?? string.Empty;
        var usuario = await _db.Usuarios
            .Include(u => u.Permiso)
            .FirstOrDefaultAsync(u => u.Correo == email && u.Activo);
        PuedeSubir = usuario is not null &&
            (usuario.PerfilId == 1 || usuario.PerfilId == 2 ||
             (usuario.PerfilId == 3 && usuario.Permiso?.PuedeCrearArchivos == true));
        PuedeEliminarEditar = usuario is not null &&
            (usuario.PerfilId == 1 || usuario.PerfilId == 2);
    }

    private static List<(CarpetaResponse, int)> OrdenarJerarquico(List<CarpetaResponse> todas, int? padreId, int nivel)
    {
        var result = new List<(CarpetaResponse, int)>();
        foreach (var c in todas.Where(x => x.CarpetaPadreId == padreId).OrderBy(x => x.Nombre))
        {
            result.Add((c, nivel));
            result.AddRange(OrdenarJerarquico(todas, c.Id, nivel + 1));
        }
        return result;
    }
}
