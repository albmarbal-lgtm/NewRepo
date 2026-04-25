namespace GastosComunes.Api.DTOs;

public record UnidadDto(
    int Id,
    string Numero,
    int? Piso,
    string PropietarioNombre,
    string? PropietarioEmail,
    string? PropietarioTelefono,
    bool Activa
);

public record CreateUnidadDto(
    string Numero,
    int? Piso,
    string PropietarioNombre,
    string? PropietarioEmail,
    string? PropietarioTelefono
);

public record UpdateUnidadDto(
    string Numero,
    int? Piso,
    string PropietarioNombre,
    string? PropietarioEmail,
    string? PropietarioTelefono,
    bool Activa
);
