using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

[Route("api/[controller]")]
[ApiController]
public class NotaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public NotaController(ApplicationDbContext context) { _context = context; }

    [HttpPost]
    public async Task<ActionResult<Nota>> PostNota(Nota nota)
    {
        nota.Fecha = DateTime.Now;
        _context.Notas.Add(nota);
        await _context.SaveChangesAsync();
        return Ok(nota);
    }
}
