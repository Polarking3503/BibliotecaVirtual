using BibliotecaVirtual.Application.Common;
using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Pages;

public class LoginModel : PageModel
{
    private readonly BibliotecaDbContext _db;

    public LoginModel(BibliotecaDbContext db) => _db = db;

    [BindProperty]
    public string Correo { get; set; } = string.Empty;

    [BindProperty]
    public string Contrasena { get; set; } = string.Empty;

    public string? Error { get; set; }

    public IActionResult OnGet()
    {
        if (!string.IsNullOrEmpty(Request.Cookies["operadorEmail"]))
            return RedirectToPage("/Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Perfil)
            .FirstOrDefaultAsync(u => u.Correo == Correo && u.Activo);

        // Mensaje genérico para no revelar si el correo existe
        if (usuario is null || string.IsNullOrEmpty(usuario.Contrasena)
            || !PasswordHelper.Verify(Contrasena, usuario.Contrasena))
        {
            Error = "Correo o contraseña incorrectos.";
            return Page();
        }

        var opts = new CookieOptions
        {
            MaxAge = TimeSpan.FromHours(8),
            SameSite = SameSiteMode.Strict,
            IsEssential = true
        };

        Response.Cookies.Append("operadorEmail", usuario.Correo, opts);
        Response.Cookies.Append("operadorNombre", usuario.NombreCompleto, opts);
        Response.Cookies.Append("operadorPerfil", usuario.Perfil.Nombre, opts);

        return RedirectToPage("/Index");
    }
}
