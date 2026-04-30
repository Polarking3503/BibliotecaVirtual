using BibliotecaVirtual.Domain.Entities;
using BibliotecaVirtual.Domain.Interfaces;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Infrastructure.Repositories;

public class CarpetaRepository : ICarpetaRepository
{
    private readonly BibliotecaDbContext _db;

    public CarpetaRepository(BibliotecaDbContext db)
    {
        _db = db;
    }

    public Task<Carpeta?> ObtenerActivaAsync(int id) =>
        _db.Carpetas.FirstOrDefaultAsync(c => c.Id == id && c.Activo);

    public Task<bool> ExisteAsync(int id) =>
        _db.Carpetas.AnyAsync(c => c.Id == id);

    public Task<List<Carpeta>> ListarRaizAsync() =>
        _db.Carpetas.Where(c => c.CarpetaPadreId == null && c.Activo).ToListAsync();

    public Task<List<Carpeta>> ListarSubCarpetasAsync(int carpetaPadreId) =>
        _db.Carpetas.Where(c => c.CarpetaPadreId == carpetaPadreId && c.Activo).ToListAsync();

    public Task<List<Banco>> ListarBancosAsync() =>
        _db.Bancos.ToListAsync();

    public Task AgregarAsync(Carpeta carpeta)
    {
        _db.Carpetas.Add(carpeta);
        return Task.CompletedTask;
    }

    public Task GuardarCambiosAsync() => _db.SaveChangesAsync();
}
