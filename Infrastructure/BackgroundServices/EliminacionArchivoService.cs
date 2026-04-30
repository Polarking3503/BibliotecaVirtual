using BibliotecaVirtual.Domain.Interfaces;

namespace BibliotecaVirtual.Infrastructure.BackgroundServices;

public class EliminacionArchivoService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EliminacionArchivoService> _logger;
    private readonly int _minutosParaEliminar;

    public EliminacionArchivoService(
        IServiceScopeFactory scopeFactory,
        ILogger<EliminacionArchivoService> logger,
        IConfiguration config)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _minutosParaEliminar = config.GetValue<int>("Archivos:MinutosParaEliminacionFisica", 2);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Servicio de eliminación de archivos iniciado. Umbral: {Minutos} minuto(s).", _minutosParaEliminar);

        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcesarEliminacionesAsync();
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ProcesarEliminacionesAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IArchivoRepository>();

            var limite = DateTime.UtcNow.AddMinutes(-_minutosParaEliminar);

            var archivos = await repo.ObtenerParaEliminacionFisicaAsync(limite);

            foreach (var archivo in archivos)
            {
                try
                {
                    if (File.Exists(archivo.RutaFisica))
                    {
                        File.Delete(archivo.RutaFisica);
                        _logger.LogInformation("Archivo físico eliminado: {Ruta}", archivo.RutaFisica);
                    }

                    // Limpiar ruta para no reintentar
                    archivo.RutaFisica = string.Empty;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al eliminar archivo físico: {Ruta}", archivo.RutaFisica);
                }
            }

            if (archivos.Count > 0)
                await repo.GuardarCambiosAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en el ciclo de eliminación de archivos.");
        }
    }
}
