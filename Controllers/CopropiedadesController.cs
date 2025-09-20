using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CopropiedadModel;

namespace royal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CopropiedadesController : ControllerBase
    {
        private readonly RoyalData _context;

        public CopropiedadesController(RoyalData context)
        {
            _context = context;
        }

        // GET: api/Copropiedades
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Copropiedad>>> GetCopropiedades()
        {
            return await _context.Copropiedades.ToListAsync();
        }

        // GET: api/Copropiedades/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Copropiedad>> GetCopropiedad(int id)
        {
            var copropiedad = await _context.Copropiedades.FindAsync(id);
            if (copropiedad == null)
                return NotFound();

            return copropiedad;
        }

        // POST: api/Copropiedades
        [HttpPost]
        public async Task<ActionResult<Copropiedad>> PostCopropiedad(Copropiedad copropiedad)
        {
            _context.Copropiedades.Add(copropiedad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCopropiedad), new { id = copropiedad.Id }, copropiedad);
        }

        // PUT: api/Copropiedades/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopropiedad(int id, Copropiedad copropiedad)
        {
            if (id != copropiedad.Id)
                return BadRequest();

            _context.Entry(copropiedad).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Copropiedades.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Copropiedades/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopropiedad(int id)
        {
            var copropiedad = await _context.Copropiedades.FindAsync(id);
            if (copropiedad == null)
                return NotFound();

            _context.Copropiedades.Remove(copropiedad);
            await _context.SaveChangesAsync();

            return NoContent();
        }


        // GET: api/Copropiedades/porciudad/CopropiedadRiobamba
[HttpGet("porciudad/{ubicacion}")]
public async Task<ActionResult<IEnumerable<Copropiedad>>> GetPorCiudad(string ubicacion)
{
    var lista = await _context.Copropiedades
        .Where(c => c.Ubicacion == ubicacion)
        .ToListAsync();

    if (!lista.Any())
        return NotFound(new { mensaje = $"No hay copropiedades en {ubicacion}" });

    return lista;
}

    }
}
