using GastosComunes.Api.Data;
using GastosComunes.Api.DTOs;
using GastosComunes.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosComunes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GastosController : ControllerBase
{
    private readonly AppDbContext _db;

    public GastosController(AppDbContext db) => _db = db;

    // GET api/gastos
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GastoComunDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GastoComunDto>>> GetAll(
        [FromQuery] EstadoGasto? estado,
        [FromQuery] int? unidadId,
        [FromQuery] int? categoriaId,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta)
    {
        var query = _db.GastosComunes
            .Include(g => g.Categoria)
            .Include(g => g.Unidad)
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(g => g.Estado == estado.Value);
        if (unidadId.HasValue)
            query = query.Where(g => g.UnidadId == unidadId.Value);
        if (categoriaId.HasValue)
            query = query.Where(g => g.CategoriaId == categoriaId.Value);
        if (desde.HasValue)
            query = query.Where(g => g.FechaEmision >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(g => g.FechaEmision <= hasta.Value);

        var gastos = await query
            .OrderByDescending(g => g.FechaEmision)
            .Select(g => ToDto(g))
            .ToListAsync();

        return Ok(gastos);
    }

    // GET api/gastos/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GastoComunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GastoComunDto>> GetById(int id)
    {
        var gasto = await _db.GastosComunes
            .Include(g => g.Categoria)
            .Include(g => g.Unidad)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gasto is null)
            return NotFound(new { mensaje = $"Gasto con id {id} no encontrado." });

        return Ok(ToDto(gasto));
    }

    // POST api/gastos
    [HttpPost]
    [ProducesResponseType(typeof(GastoComunDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GastoComunDto>> Create([FromBody] CreateGastoComunDto dto)
    {
        if (!await _db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId && c.Activa))
            return BadRequest(new { mensaje = "La categoría especificada no existe o está inactiva." });

        if (dto.UnidadId.HasValue && !await _db.Unidades.AnyAsync(u => u.Id == dto.UnidadId && u.Activa))
            return BadRequest(new { mensaje = "La unidad especificada no existe o está inactiva." });

        if (dto.Monto <= 0)
            return BadRequest(new { mensaje = "El monto debe ser mayor a cero." });

        var gasto = new GastoComun
        {
            Descripcion = dto.Descripcion,
            Monto = dto.Monto,
            FechaVencimiento = dto.FechaVencimiento,
            CategoriaId = dto.CategoriaId,
            UnidadId = dto.UnidadId,
            Notas = dto.Notas
        };

        _db.GastosComunes.Add(gasto);
        await _db.SaveChangesAsync();

        await _db.Entry(gasto).Reference(g => g.Categoria).LoadAsync();
        if (gasto.UnidadId.HasValue)
            await _db.Entry(gasto).Reference(g => g.Unidad).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = gasto.Id }, ToDto(gasto));
    }

    // PUT api/gastos/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(GastoComunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GastoComunDto>> Update(int id, [FromBody] UpdateGastoComunDto dto)
    {
        var gasto = await _db.GastosComunes
            .Include(g => g.Categoria)
            .Include(g => g.Unidad)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gasto is null)
            return NotFound(new { mensaje = $"Gasto con id {id} no encontrado." });

        if (gasto.Estado == EstadoGasto.Anulado)
            return BadRequest(new { mensaje = "No se puede modificar un gasto anulado." });

        if (!await _db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId && c.Activa))
            return BadRequest(new { mensaje = "La categoría especificada no existe o está inactiva." });

        if (dto.UnidadId.HasValue && !await _db.Unidades.AnyAsync(u => u.Id == dto.UnidadId && u.Activa))
            return BadRequest(new { mensaje = "La unidad especificada no existe o está inactiva." });

        if (dto.Monto <= 0)
            return BadRequest(new { mensaje = "El monto debe ser mayor a cero." });

        gasto.Descripcion = dto.Descripcion;
        gasto.Monto = dto.Monto;
        gasto.FechaVencimiento = dto.FechaVencimiento;
        gasto.CategoriaId = dto.CategoriaId;
        gasto.UnidadId = dto.UnidadId;
        gasto.Estado = dto.Estado;
        gasto.FechaPago = dto.FechaPago;
        gasto.Notas = dto.Notas;

        await _db.SaveChangesAsync();
        await _db.Entry(gasto).Reference(g => g.Categoria).LoadAsync();
        if (gasto.UnidadId.HasValue)
            await _db.Entry(gasto).Reference(g => g.Unidad).LoadAsync();

        return Ok(ToDto(gasto));
    }

    // PATCH api/gastos/5/pagar
    [HttpPatch("{id:int}/pagar")]
    [ProducesResponseType(typeof(GastoComunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GastoComunDto>> Pagar(int id, [FromBody] PagarGastoComunDto dto)
    {
        var gasto = await _db.GastosComunes
            .Include(g => g.Categoria)
            .Include(g => g.Unidad)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gasto is null)
            return NotFound(new { mensaje = $"Gasto con id {id} no encontrado." });

        if (gasto.Estado == EstadoGasto.Pagado)
            return BadRequest(new { mensaje = "El gasto ya se encuentra pagado." });

        if (gasto.Estado == EstadoGasto.Anulado)
            return BadRequest(new { mensaje = "No se puede pagar un gasto anulado." });

        gasto.Estado = EstadoGasto.Pagado;
        gasto.FechaPago = dto.FechaPago ?? DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(ToDto(gasto));
    }

    // PATCH api/gastos/5/anular
    [HttpPatch("{id:int}/anular")]
    [ProducesResponseType(typeof(GastoComunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GastoComunDto>> Anular(int id)
    {
        var gasto = await _db.GastosComunes
            .Include(g => g.Categoria)
            .Include(g => g.Unidad)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (gasto is null)
            return NotFound(new { mensaje = $"Gasto con id {id} no encontrado." });

        if (gasto.Estado == EstadoGasto.Anulado)
            return BadRequest(new { mensaje = "El gasto ya está anulado." });

        gasto.Estado = EstadoGasto.Anulado;
        await _db.SaveChangesAsync();

        return Ok(ToDto(gasto));
    }

    // DELETE api/gastos/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var gasto = await _db.GastosComunes.FindAsync(id);

        if (gasto is null)
            return NotFound(new { mensaje = $"Gasto con id {id} no encontrado." });

        if (gasto.Estado == EstadoGasto.Pagado)
            return BadRequest(new { mensaje = "No se puede eliminar un gasto pagado. Use anular en su lugar." });

        _db.GastosComunes.Remove(gasto);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static GastoComunDto ToDto(GastoComun g) => new(
        g.Id,
        g.Descripcion,
        g.Monto,
        g.FechaEmision,
        g.FechaVencimiento,
        g.FechaPago,
        g.Estado.ToString(),
        g.Notas,
        g.CategoriaId,
        g.Categoria?.Nombre ?? string.Empty,
        g.UnidadId,
        g.Unidad?.Numero
    );
}
