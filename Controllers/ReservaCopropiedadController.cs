using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using reservaCopropiedadModels;
using reservaCopropiedadModels.DTOs;

namespace royal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaCopropiedadController : ControllerBase
    {
        private readonly RoyalData _context;

        public ReservaCopropiedadController(RoyalData context)
        {
            _context = context;
        }

        // GET: api/ReservaCopropiedad
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservaCopropiedad>>> GetReservas()
        {
            return await _context.ReservasCopropiedades
                .Include(r => r.Usuario)
                .Include(r => r.Copropiedad)
                .ToListAsync();
        }

        // GET: api/ReservaCopropiedad/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservaCopropiedad>> GetReserva(int id)
        {
            var reserva = await _context.ReservasCopropiedades
                .Include(r => r.Usuario)
                .Include(r => r.Copropiedad)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reserva == null) return NotFound();

            return reserva;
        }

        // POST: api/ReservaCopropiedad
        [HttpPost]
        public async Task<ActionResult<ReservaCopropiedad>> PostReserva(ReservaCreateDTO dto)
        {
            var reserva = new ReservaCopropiedad
            {
                UsuarioId = dto.UsuarioId,
                CopropiedadId = dto.CopropiedadId,
                FechaEntrada = dto.FechaEntrada,
                FechaSalida = dto.FechaSalida,
                HabSencillas = dto.HabSencillas,
                HabDobles = dto.HabDobles,
                HabTriples = dto.HabTriples,
                CostoTotal = dto.CostoTotal
            };

            _context.ReservasCopropiedades.Add(reserva);
            await _context.SaveChangesAsync();

            // Traemos la reserva creada con datos relacionados
            var reservaCreada = await _context.ReservasCopropiedades
                .Include(r => r.Usuario)
                .Include(r => r.Copropiedad)
                .FirstOrDefaultAsync(r => r.Id == reserva.Id);

            return CreatedAtAction(nameof(GetReserva), new { id = reserva.Id }, reservaCreada);
        }

        // PUT: api/ReservaCopropiedad/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, ReservaCreateDTO dto)
        {
            var reserva = await _context.ReservasCopropiedades.FindAsync(id);
            if (reserva == null) return NotFound();

            reserva.UsuarioId = dto.UsuarioId;
            reserva.CopropiedadId = dto.CopropiedadId;
            reserva.FechaEntrada = dto.FechaEntrada;
            reserva.FechaSalida = dto.FechaSalida;
            reserva.HabSencillas = dto.HabSencillas;
            reserva.HabDobles = dto.HabDobles;
            reserva.HabTriples = dto.HabTriples;
            reserva.CostoTotal = dto.CostoTotal;

            _context.Entry(reserva).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ReservaCopropiedad/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            var reserva = await _context.ReservasCopropiedades.FindAsync(id);
            if (reserva == null) return NotFound();

            _context.ReservasCopropiedades.Remove(reserva);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
