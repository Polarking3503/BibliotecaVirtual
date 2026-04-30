namespace BibliotecaVirtual.Application.DTOs;

public record CrearCarpetaRequest(
    string Nombre,
    int? CarpetaPadreId,
    int? BancoId);

public record CarpetaResponse(
    int Id,
    string Nombre,
    int? CarpetaPadreId,
    int? BancoId,
    bool EsSistema,
    bool Activo);

public record BancoResponse(
    int Id,
    string Nombre);
