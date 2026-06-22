namespace GastosComunes.Api.Models;

public class Unidad
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int? Piso { get; set; }
    public string PropietarioNombre { get; set; } = string.Empty;
    public string? PropietarioEmail { get; set; }
    public string? PropietarioTelefono { get; set; }
    public bool Activa { get; set; } = true;

    public ICollection<GastoComun> GastosComunes { get; set; } = new List<GastoComun>();
}
