namespace GastosComunes.Api.DTOs;

public record CategoriaDto(int Id, string Nombre, string? Descripcion, bool Activa);

public record CreateCategoriaDto(string Nombre, string? Descripcion);

public record UpdateCategoriaDto(string Nombre, string? Descripcion, bool Activa);
