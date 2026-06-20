using GastosComunes.Api.Data;
using GastosComunes.Api.DTOs;
using GastosComunes.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GastosComunes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriasController(AppDbContext db) => _db = db;

    // GET api/categorias
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAll([FromQuery] bool? soloActivas)
    {
        var query = _db.Categorias.AsQueryable();

        if (soloActivas == true)
            query = query.Where(c => c.Activa);

        var categorias = await query
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Descripcion, c.Activa, c.Color))
            .ToListAsync();

        return Ok(categorias);
    }

    // GET api/categorias/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> GetById(int id)
    {
        var categoria = await _db.Categorias.FindAsync(id);

        if (categoria is null)
            return NotFound(new { mensaje = $"Categoría con id {id} no encontrada." });

        return Ok(new CategoriaDto(categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activa, categoria.Color));
    }

    // POST api/categorias
    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoriaDto>> Create([FromBody] CreateCategoriaDto dto)
    {
        if (await _db.Categorias.AnyAsync(c => c.Nombre == dto.Nombre))
            return BadRequest(new { mensaje = "Ya existe una categoría con ese nombre." });

        var categoria = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Color = dto.Color
        };

        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = categoria.Id },
            new CategoriaDto(categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activa));
    }

    // PUT api/categorias/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> Update(int id, [FromBody] UpdateCategoriaDto dto)
    {
        var categoria = await _db.Categorias.FindAsync(id);

        if (categoria is null)
            return NotFound(new { mensaje = $"Categoría con id {id} no encontrada." });

        if (await _db.Categorias.AnyAsync(c => c.Nombre == dto.Nombre && c.Id != id))
            return BadRequest(new { mensaje = "Ya existe otra categoría con ese nombre." });

        categoria.Nombre = dto.Nombre;
        categoria.Descripcion = dto.Descripcion;
        categoria.Activa = dto.Activa;
        categoria.Color = dto.Color;

        await _db.SaveChangesAsync();

        return Ok(new CategoriaDto(categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Activa, categoria.Color));
    }

    // DELETE api/categorias/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _db.Categorias
            .Include(c => c.GastosComunes)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria is null)
            return NotFound(new { mensaje = $"Categoría con id {id} no encontrada." });

        if (categoria.GastosComunes.Any())
            return BadRequest(new { mensaje = "No se puede eliminar una categoría con gastos asociados. Desactívela en su lugar." });

        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
