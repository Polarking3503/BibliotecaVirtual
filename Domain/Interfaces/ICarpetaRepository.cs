using BibliotecaVirtual.Domain.Entities;

namespace BibliotecaVirtual.Domain.Interfaces;

public interface ICarpetaRepository
{
    Task<Carpeta?> ObtenerActivaAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<List<Carpeta>> ListarRaizAsync();
    Task<List<Carpeta>> ListarSubCarpetasAsync(int carpetaPadreId);
    Task<List<Banco>> ListarBancosAsync();
    Task AgregarAsync(Carpeta carpeta);
    Task GuardarCambiosAsync();
}
