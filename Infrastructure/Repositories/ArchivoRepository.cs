using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class ArchivoRepository : IArchivoRepository
{
    private readonly BibliotecaDbContext _db;

    public ArchivoRepository(BibliotecaDbContext db)
    {
        _db = db;
    }

    public Task<Archivo?> ObtenerActivoAsync(int id) =>
        _db.Archivos.FirstOrDefaultAsync(a => a.Id == id && a.Activo);

    public Task<List<Archivo>> ListarPorCarpetaAsync(int carpetaId) =>
        _db.Archivos.Where(a => a.CarpetaId == carpetaId && a.Activo).ToListAsync();

    public Task<List<HistorialArchivo>> ListarHistorialAsync() =>
        _db.HistorialArchivos.OrderByDescending(h => h.Fecha).ToListAsync();

    public Task<List<Archivo>> ObtenerParaEliminacionFisicaAsync(DateTime limite) =>
        _db.Archivos
            .Where(a => !a.Activo
                && a.EliminadoEn.HasValue
                && a.EliminadoEn.Value <= limite
                && a.RutaFisica != string.Empty)
            .ToListAsync();

    public Task AgregarAsync(Archivo archivo)
    {
        _db.Archivos.Add(archivo);
        return Task.CompletedTask;
    }

    public Task AgregarHistorialAsync(HistorialArchivo historial)
    {
        _db.HistorialArchivos.Add(historial);
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
