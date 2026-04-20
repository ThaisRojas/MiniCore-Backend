using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

[Route("api/[controller]")]
[ApiController]
public class ReporteController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public ReporteController(ApplicationDbContext context) { _context = context; }

    [HttpGet("calificacionesFinales/{idBanner}")]
    public async Task<IActionResult> GetReporte(string idBanner)
    {
        var alumno = await _context.Alumnos.Include(a => a.Notas)
            .FirstOrDefaultAsync(a => a.IdBanner == idBanner);

        if (alumno == null) return NotFound();

        var p1 = alumno.Notas.FirstOrDefault(n => n.Progreso == 1)?.NotaValor ?? 0;
        var p2 = alumno.Notas.FirstOrDefault(n => n.Progreso == 2)?.NotaValor ?? 0;

        decimal acumulado = (p1 * 0.25m) + (p2 * 0.35m);
        decimal notaNecesaria = (6.0m - acumulado) / 0.40m;

        return Ok(new
        {
            nombre = alumno.Name,
            progreso1 = p1,
            progreso2 = p2,
            notaNecesariaP3 = notaNecesaria > 0 ? Math.Round(notaNecesaria, 2) : 0
        });
    }
}
