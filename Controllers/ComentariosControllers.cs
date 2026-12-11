using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResgateAnimal.Api.Data;
using ResgateAnimal.Api.Models;

namespace ResgateAnimal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComentariosController : ControllerBase
{
    private readonly AppDbContext _db;
    public ComentariosController(AppDbContext db) => _db = db;


    [HttpGet]
    public async Task<ActionResult<IEnumerable<Comentario>>> Listar()
        => await _db.Comentarios.AsNoTracking()
                                .OrderByDescending(c => c.CriadoEm)
                                .ToListAsync();

    // POST /api/comentarios — postar comentário
    [HttpPost]
    public async Task<ActionResult<Comentario>> Criar(Comentario comentario)
    {
        comentario.Id = 0;
        comentario.CriadoEm = DateTime.UtcNow;
        comentario.EditadoEm = null;

        _db.Comentarios.Add(comentario);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Buscar), new { id = comentario.Id }, comentario);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Comentario>> Buscar(int id)
    {
        var c = await _db.Comentarios.FindAsync(id);
        return c is null ? NotFound() : c;
    }

    // PUT /api/comentarios/5 — editar comentário
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, Comentario entrada)
    {
        var c = await _db.Comentarios.FindAsync(id);
        if (c is null) return NotFound();

        c.Autor = entrada.Autor;
        c.Texto = entrada.Texto;
        c.EditadoEm = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var c = await _db.Comentarios.FindAsync(id);
        if (c is null) return NotFound();

        _db.Comentarios.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
