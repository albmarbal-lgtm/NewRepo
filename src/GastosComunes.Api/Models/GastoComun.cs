namespace GastosComunes.Api.Models;

public class GastoComun
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
    public DateTime FechaVencimiento { get; set; }
    public DateTime? FechaPago { get; set; }
    public EstadoGasto Estado { get; set; } = EstadoGasto.Pendiente;
    public string? Notas { get; set; }

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int? UnidadId { get; set; }
    public Unidad? Unidad { get; set; }
}
