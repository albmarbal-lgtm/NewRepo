namespace GastosComunes.Api.DTOs;

public record CategoriaDto(int Id, string Nombre, string? Descripcion, bool Activa, string Color);

public record CreateCategoriaDto(string Nombre, string? Descripcion, string Color = "#6B7280");

public record UpdateCategoriaDto(string Nombre, string? Descripcion, bool Activa, string Color = "#6B7280");
