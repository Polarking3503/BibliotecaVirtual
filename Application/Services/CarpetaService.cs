using BibliotecaVirtual.Application.Common;
using BibliotecaVirtual.Application.DTOs;
using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;

namespace BibliotecaVirtual.Application.Services;

public class CarpetaService
{
    private readonly ICarpetaRepository _carpetas;
    private readonly IUsuarioRepository _usuarios;

    public CarpetaService(ICarpetaRepository carpetas, IUsuarioRepository usuarios)
    {
        _carpetas = carpetas;
        _usuarios = usuarios;
    }

    private async Task<bool> PuedeCrearCarpetaAsync(string operadorCorreo)
    {
        if (string.IsNullOrWhiteSpace(operadorCorreo)) return false;

        var usuario = await _usuarios.ObtenerActivoConPermisoAsync(operadorCorreo);

        if (usuario is null) return false;

        return usuario.PerfilId == 1
            || usuario.PerfilId == 2
            || (usuario.PerfilId == 3 && usuario.Permiso?.PuedeCrearCarpetas == true);
    }

    public async Task<ResultadoOperacion<CarpetaResponse>> CrearCarpetaAsync(CrearCarpetaRequest request, string operadorCorreo)
    {
        if (!await PuedeCrearCarpetaAsync(operadorCorreo))
            return ResultadoOperacion<CarpetaResponse>.Fallo("Sin permisos para crear carpetas.");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            return ResultadoOperacion<CarpetaResponse>.Fallo("El nombre de la carpeta es obligatorio.");

        if (request.CarpetaPadreId.HasValue)
        {
            var padre = await _carpetas.ObtenerActivaAsync(request.CarpetaPadreId.Value);
            if (padre is null)
                return ResultadoOperacion<CarpetaResponse>.Fallo("La carpeta padre no existe o está inactiva.");
        }

        var carpeta = new Carpeta
        {
            Nombre = request.Nombre,
            CarpetaPadreId = request.CarpetaPadreId,
            BancoId = request.BancoId,
            EsSistema = false,
            Activo = true
        };

        await _carpetas.AgregarAsync(carpeta);
        await _carpetas.GuardarCambiosAsync();

        return ResultadoOperacion<CarpetaResponse>.Ok(
            new CarpetaResponse(carpeta.Id, carpeta.Nombre, carpeta.CarpetaPadreId, carpeta.BancoId, carpeta.EsSistema, carpeta.Activo));
    }

    public async Task<List<CarpetaResponse>> ListarCarpetasRaizAsync()
    {
        var carpetas = await _carpetas.ListarRaizAsync();
        return carpetas.Select(c => new CarpetaResponse(c.Id, c.Nombre, c.CarpetaPadreId, c.BancoId, c.EsSistema, c.Activo)).ToList();
    }

    public async Task<ResultadoOperacion<List<CarpetaResponse>>> ListarSubCarpetasAsync(int carpetaId)
    {
        if (!await _carpetas.ExisteAsync(carpetaId))
            return ResultadoOperacion<List<CarpetaResponse>>.Fallo("Carpeta no encontrada.");

        var subcarpetas = await _carpetas.ListarSubCarpetasAsync(carpetaId);
        return ResultadoOperacion<List<CarpetaResponse>>.Ok(
            subcarpetas.Select(c => new CarpetaResponse(c.Id, c.Nombre, c.CarpetaPadreId, c.BancoId, c.EsSistema, c.Activo)).ToList());
    }

    public async Task<List<BancoResponse>> ListarBancosAsync()
    {
        var bancos = await _carpetas.ListarBancosAsync();
        return bancos.Select(b => new BancoResponse(b.Id, b.Nombre)).ToList();
    }
}
