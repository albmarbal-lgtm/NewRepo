using GastosComunes.Api.Data;
using GastosComunes.Api.DTOs;
using GastosComunes.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosComunes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UnidadesController : ControllerBase
{
    private readonly AppDbContext _db;

    public UnidadesController(AppDbContext db) => _db = db;

    // GET api/unidades
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UnidadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UnidadDto>>> GetAll([FromQuery] bool? soloActivas)
    {
        var query = _db.Unidades.AsQueryable();

        if (soloActivas == true)
            query = query.Where(u => u.Activa);

        var unidades = await query
            .OrderBy(u => u.Piso)
            .ThenBy(u => u.Numero)
            .Select(u => new UnidadDto(u.Id, u.Numero, u.Piso, u.PropietarioNombre,
                                       u.PropietarioEmail, u.PropietarioTelefono, u.Activa))
            .ToListAsync();

        return Ok(unidades);
    }

    // GET api/unidades/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UnidadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UnidadDto>> GetById(int id)
    {
        var unidad = await _db.Unidades.FindAsync(id);

        if (unidad is null)
            return NotFound(new { mensaje = $"Unidad con id {id} no encontrada." });

        return Ok(new UnidadDto(unidad.Id, unidad.Numero, unidad.Piso, unidad.PropietarioNombre,
                                 unidad.PropietarioEmail, unidad.PropietarioTelefono, unidad.Activa));
    }

    // GET api/unidades/5/gastos
    [HttpGet("{id:int}/gastos")]
    [ProducesResponseType(typeof(IEnumerable<GastoComunDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<GastoComunDto>>> GetGastos(int id, [FromQuery] EstadoGasto? estado)
    {
        if (!await _db.Unidades.AnyAsync(u => u.Id == id))
            return NotFound(new { mensaje = $"Unidad con id {id} no encontrada." });

        var query = _db.GastosComunes
            .Include(g => g.Categoria)
            .Where(g => g.UnidadId == id);

        if (estado.HasValue)
            query = query.Where(g => g.Estado == estado.Value);

        var gastos = await query
            .OrderByDescending(g => g.FechaEmision)
            .Select(g => new GastoComunDto(
                g.Id, g.Descripcion, g.Monto, g.FechaEmision, g.FechaVencimiento,
                g.FechaPago, g.Estado.ToString(), g.Notas,
                g.CategoriaId, g.Categoria.Nombre, g.UnidadId, null))
            .ToListAsync();

        return Ok(gastos);
    }

    // POST api/unidades
    [HttpPost]
    [ProducesResponseType(typeof(UnidadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UnidadDto>> Create([FromBody] CreateUnidadDto dto)
    {
        if (await _db.Unidades.AnyAsync(u => u.Numero == dto.Numero))
            return BadRequest(new { mensaje = $"Ya existe una unidad con el número '{dto.Numero}'." });

        var unidad = new Unidad
        {
            Numero = dto.Numero,
            Piso = dto.Piso,
            PropietarioNombre = dto.PropietarioNombre,
            PropietarioEmail = dto.PropietarioEmail,
            PropietarioTelefono = dto.PropietarioTelefono
        };

        _db.Unidades.Add(unidad);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = unidad.Id },
            new UnidadDto(unidad.Id, unidad.Numero, unidad.Piso, unidad.PropietarioNombre,
                           unidad.PropietarioEmail, unidad.PropietarioTelefono, unidad.Activa));
    }

    // PUT api/unidades/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UnidadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UnidadDto>> Update(int id, [FromBody] UpdateUnidadDto dto)
    {
        var unidad = await _db.Unidades.FindAsync(id);

        if (unidad is null)
            return NotFound(new { mensaje = $"Unidad con id {id} no encontrada." });

        if (await _db.Unidades.AnyAsync(u => u.Numero == dto.Numero && u.Id != id))
            return BadRequest(new { mensaje = $"Ya existe otra unidad con el número '{dto.Numero}'." });

        unidad.Numero = dto.Numero;
        unidad.Piso = dto.Piso;
        unidad.PropietarioNombre = dto.PropietarioNombre;
        unidad.PropietarioEmail = dto.PropietarioEmail;
        unidad.PropietarioTelefono = dto.PropietarioTelefono;
        unidad.Activa = dto.Activa;

        await _db.SaveChangesAsync();

        return Ok(new UnidadDto(unidad.Id, unidad.Numero, unidad.Piso, unidad.PropietarioNombre,
                                 unidad.PropietarioEmail, unidad.PropietarioTelefono, unidad.Activa));
    }

    // DELETE api/unidades/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var unidad = await _db.Unidades
            .Include(u => u.GastosComunes)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (unidad is null)
            return NotFound(new { mensaje = $"Unidad con id {id} no encontrada." });

        if (unidad.GastosComunes.Any())
            return BadRequest(new { mensaje = "No se puede eliminar una unidad con gastos asociados. Desactívela en su lugar." });

        _db.Unidades.Remove(unidad);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
