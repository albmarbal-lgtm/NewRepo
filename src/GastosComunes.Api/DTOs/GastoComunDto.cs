using GastosComunes.Api.Models;

namespace GastosComunes.Api.DTOs;

public record GastoComunDto(
    int Id,
    string Descripcion,
    decimal Monto,
    DateTime FechaEmision,
    DateTime FechaVencimiento,
    DateTime? FechaPago,
    string Estado,
    string? Notas,
    int CategoriaId,
    string CategoriaNombre,
    int? UnidadId,
    string? UnidadNumero
);

public record CreateGastoComunDto(
    string Descripcion,
    decimal Monto,
    DateTime FechaVencimiento,
    int CategoriaId,
    int? UnidadId,
    string? Notas
);

public record UpdateGastoComunDto(
    string Descripcion,
    decimal Monto,
    DateTime FechaVencimiento,
    int CategoriaId,
    int? UnidadId,
    EstadoGasto Estado,
    DateTime? FechaPago,
    string? Notas
);

public record PagarGastoComunDto(DateTime? FechaPago);
