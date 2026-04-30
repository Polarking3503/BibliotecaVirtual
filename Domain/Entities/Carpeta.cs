namespace BibliotecaVirtual.Domain.Entities;

public class Carpeta
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? CarpetaPadreId { get; set; }
    public Carpeta? CarpetaPadre { get; set; }
    public int? BancoId { get; set; }
    public Banco? Banco { get; set; }
    public bool EsSistema { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Carpeta> SubCarpetas { get; set; } = new List<Carpeta>();
    public ICollection<Archivo> Archivos { get; set; } = new List<Archivo>();
}
