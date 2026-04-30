namespace BibliotecaVirtual.Application.DTOs;

public record ArchivoResponse(
    int Id,
    string Nombre,
    string Descripcion,
    string Extension,
    int CarpetaId,
    bool Activo,
    DateTime CreadoEn,
    string CreadoPor);

public record EditarArchivoRequest(
    string Nombre,
    string Descripcion);

public record HistorialArchivoResponse(
    int Id,
    int ArchivoId,
    string UsuarioCorreo,
    string Accion,
    DateTime Fecha);

public class SubirArchivoForm
{
    public IFormFile Archivo { get; set; } = null!;
    public int CarpetaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}
