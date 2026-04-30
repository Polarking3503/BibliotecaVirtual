namespace BibliotecaVirtual.Domain.Entities;

public class PermisoUsuario
{
    public int Id { get; set; }
    public string UsuarioCorreo { get; set; } = string.Empty;
    public Usuario Usuario { get; set; } = null!;
    public bool PuedeCrearCarpetas { get; set; }
    public bool PuedeCrearArchivos { get; set; }
}
