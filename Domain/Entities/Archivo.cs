namespace BibliotecaVirtual.Domain.Entities;

public class Archivo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string RutaFisica { get; set; } = string.Empty;
    public int CarpetaId { get; set; }
    public Carpeta Carpeta { get; set; } = null!;
    public string Extension { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public string CreadoPor { get; set; } = string.Empty;
    public DateTime? EliminadoEn { get; set; }
    public ICollection<HistorialArchivo> Historial { get; set; } = new List<HistorialArchivo>();
}
