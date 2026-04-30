namespace BibliotecaVirtual.Domain.Entities;

public class HistorialArchivo
{
    public int Id { get; set; }
    public int ArchivoId { get; set; }
    public Archivo Archivo { get; set; } = null!;
    public string UsuarioCorreo { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
