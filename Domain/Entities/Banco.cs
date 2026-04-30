namespace BibliotecaVirtual.Domain.Entities;

public class Banco
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Carpeta> Carpetas { get; set; } = new List<Carpeta>();
}
