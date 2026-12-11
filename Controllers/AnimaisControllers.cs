using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResgateAnimal.Api.Data;
using ResgateAnimal.Api.Models;

namespace ResgateAnimal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimaisController : ControllerBase
{
    private readonly AppDbContext _db;
    public AnimaisController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Animal>>> Listar()
        => await _db.Animais.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Animal>> Buscar(int id)
    {
        var animal = await _db.Animais.FindAsync(id);
        return animal is null ? NotFound() : animal;
    }

    [HttpPost]
    public async Task<ActionResult<Animal>> Criar(Animal animal)
    {
        _db.Animais.Add(animal);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Buscar), new { id = animal.Id }, animal);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, Animal animal)
    {
        if (id != animal.Id) return BadRequest();
        _db.Entry(animal).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/animais/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var animal = await _db.Animais.FindAsync(id);
        if (animal is null) return NotFound();
        _db.Animais.Remove(animal);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
