using BibliotecaVirtual.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaVirtual.Controllers;

[ApiController]
[Route("api/perfiles")]
public class PerfilesController : ControllerBase
{
    private readonly BibliotecaDbContext _db;

    public PerfilesController(BibliotecaDbContext db) => _db = db;

    /// <summary>
    /// Lista todos los perfiles disponibles en el sistema.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var perfiles = await _db.Perfiles
            .Select(p => new { p.Id, p.Nombre })
            .ToListAsync();
        return Ok(perfiles);
    }
}
