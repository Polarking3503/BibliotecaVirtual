using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Domain.Interfaces;

public interface IArchivoRepository
{
    Task<Archivo?> ObtenerActivoAsync(int id);
    Task<List<Archivo>> ListarPorCarpetaAsync(int carpetaId);
    Task<List<HistorialArchivo>> ListarHistorialAsync();
    Task<List<Archivo>> ObtenerParaEliminacionFisicaAsync(DateTime limite);
    Task AgregarAsync(Archivo archivo);
    Task AgregarHistorialAsync(HistorialArchivo historial);
    Task GuardarCambiosAsync();
}
