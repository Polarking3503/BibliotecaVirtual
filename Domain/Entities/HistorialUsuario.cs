namespace BibliotecaVirtual.Domain.Entities;

public class HistorialUsuario
{
    public int Id { get; set; }
    public string UsuarioCorreo { get; set; } = string.Empty;
    public Usuario Usuario { get; set; } = null!;
    public string Accion { get; set; } = string.Empty;
    public string RealizadoPor { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
