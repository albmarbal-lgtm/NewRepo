namespace GastosComunes.Api.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activa { get; set; } = true;
    public string Color { get; set; } = "#6B7280";

    public ICollection<GastoComun> GastosComunes { get; set; } = new List<GastoComun>();
}
