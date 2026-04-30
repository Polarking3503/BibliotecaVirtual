using BibliotecaVirtual.Application.Services;
using BibliotecaVirtual.Application.Common;
using BibliotecaVirtual.Domain.Interfaces;
using BibliotecaVirtual.Infrastructure.BackgroundServices;
using BibliotecaVirtual.Infrastructure.Data;
using BibliotecaVirtual.Infrastructure.Repositories;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers + Razor Pages
builder.Services.AddControllers();
builder.Services.AddRazorPages();

// OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Biblioteca Virtual API", Version = "v1" });
});

// EF Core con SQLite
builder.Services.AddDbContext<BibliotecaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories (Infrastructure)
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ICarpetaRepository, CarpetaRepository>();
builder.Services.AddScoped<IArchivoRepository, ArchivoRepository>();

// Application services
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<CarpetaService>();
builder.Services.AddScoped<ArchivoService>();

// Background service para eliminación física de archivos
builder.Services.AddHostedService<EliminacionArchivoService>();

// Límite de tamaño para subida de archivos (500 MB)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o =>
    o.MultipartBodyLengthLimit = 500L * 1024 * 1024);
builder.WebHost.ConfigureKestrel(o =>
    o.Limits.MaxRequestBodySize = 500L * 1024 * 1024);

var app = builder.Build();

// Manejo global de excepciones
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        var feature = context.Features.Get<IExceptionHandlerPathFeature>();
        await context.Response.WriteAsJsonAsync(new
        {
            error = "Error interno del servidor.",
            detalle = app.Environment.IsDevelopment() ? feature?.Error?.Message : null
        });
    });
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Biblioteca Virtual API v1"));
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Redirigir a login si no hay sesión activa
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? "";
    var email = context.Request.Cookies["operadorEmail"];
    var esPublica = path.StartsWith("/Login", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/Logout", StringComparison.OrdinalIgnoreCase)
                 || path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase);

    if (string.IsNullOrEmpty(email) && !esPublica)
    {
        context.Response.Redirect("/Login");
        return;
    }
    await next(context);
});

app.MapControllers();
app.MapRazorPages();

// Aplicar migraciones y establecer contraseña del admin si no tiene
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BibliotecaDbContext>();
    db.Database.Migrate();

    var admin = db.Usuarios.FirstOrDefault(u => u.Correo == "admin@biblioteca.com");
    if (admin is not null && string.IsNullOrEmpty(admin.Contrasena))
    {
        admin.Contrasena = PasswordHelper.Hash("Admin123!");
        db.SaveChanges();
    }
}

app.Run();
