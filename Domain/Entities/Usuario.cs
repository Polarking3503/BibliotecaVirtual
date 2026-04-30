namespace BibliotecaVirtual.Domain.Entities;

public class Usuario
{
    public string Correo { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string? Contrasena { get; set; }
    public int PerfilId { get; set; }
    public Perfil Perfil { get; set; } = null!;
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public string CreadoPor { get; set; } = string.Empty;
    public PermisoUsuario? Permiso { get; set; }
    public ICollection<HistorialUsuario> Historial { get; set; } = new List<HistorialUsuario>();
}
