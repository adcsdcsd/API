
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MultimediaModel;  // Importar el espacio de nombres donde está la clase Multimedia


namespace royal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MultimediasController : ControllerBase
    {
        private readonly RoyalData _context;

        public MultimediasController(RoyalData context)
        {
            _context = context;
        }

        // GET: api/Multimedia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimedia()
        {
            return await _context.Multimedias.ToListAsync();
        }

// GET: api/Multimedia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Multimedia>> GetMultimedia(int id)
        {
            var multimedia = await _context.Multimedias.FindAsync(id);

            if (multimedia == null)
            {
             return NotFound();
            }

            return multimedia;
        }



        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMultimedia(int id, Multimedia multimedia)
        {
            if (id != multimedia.Id)
            {
                return BadRequest();
            }

            _context.Entry(multimedia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MultimediaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }


        [HttpPost]
        public async Task<ActionResult<Multimedia>> PostMultimedia(Multimedia multimedia)
        {
            _context.Multimedias.Add(multimedia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMultimedia", new { id = multimedia.Id }, multimedia);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMultimedia(int id)
        {
            var multimedia = await _context.Multimedias.FindAsync(id);
            if (multimedia == null)
            {
                return NotFound();
            }

            _context.Multimedias.Remove(multimedia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        



        // GET: api/Multimedia/carrusel
[HttpGet("carrusel")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimediaByUbicacionCarrusel()
{
    // Filtramos los elementos donde la ubicación es "carrusel"
    var multimediaCarrusel = await _context.Multimedias
        .Where(m => m.Ubicacion == "carrusel")
        .ToListAsync();

    // Si no se encuentra ningún elemento, devolvemos NotFound
    if (multimediaCarrusel == null || multimediaCarrusel.Count == 0)
    {
        return NotFound();
    }

    // Devolvemos la lista de multimedia con ubicación "carrusel"
    return multimediaCarrusel;
}

        // GET: api/Multimedia/home
[HttpGet("home")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimediaByUbicacionhome()
{
    // Filtramos los elementos donde la ubicación es "carrusel"
    var multimediahome = await _context.Multimedias
        .Where(m => m.Ubicacion == "home")
        .ToListAsync();

    // Si no se encuentra ningún elemento, devolvemos NotFound
    if (multimediahome == null || multimediahome.Count == 0)
    {
        return NotFound();
    }

    // Devolvemos la lista de multimedia con ubicación "carrusel"
    return multimediahome;
}


[HttpGet("turismo")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimediaByUbicacionturismo()
{
    // Filtramos los elementos donde la ubicación es "carrusel"
    var multimediaturismo = await _context.Multimedias
        .Where(m => m.Ubicacion == "turismo")
        .ToListAsync();

    // Si no se encuentra ningún elemento, devolvemos NotFound
    if (multimediaturismo == null || multimediaturismo.Count == 0)
    {
        return NotFound();
    }

    // Devolvemos la lista de multimedia con ubicación "carrusel"
    return multimediaturismo;
}


[HttpGet("ciudades")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimediaByUbicacionciudades()
{
    // Filtramos los elementos donde la ubicación es "carrusel"
    var multimediaciudades = await _context.Multimedias
        .Where(m => m.Ubicacion == "ciudades")
        .ToListAsync();

    // Si no se encuentra ningún elemento, devolvemos NotFound
    if (multimediaciudades == null || multimediaciudades.Count == 0)
    {
        return NotFound();
    }

    // Devolvemos la lista de multimedia con ubicación "carrusel"
    return multimediaciudades;
}

[HttpGet("CiudadesCopropiedades")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetMultimediaByUbicacionCiudadesCopropiedades()
{
    // Filtramos los elementos donde la ubicación es "carrusel"
    var multimediaCiudadesCopropiedades = await _context.Multimedias
        .Where(m => m.Ubicacion == "CiudadesCopropiedades")
        .ToListAsync();

    // Si no se encuentra ningún elemento, devolvemos NotFound
    if (multimediaCiudadesCopropiedades == null || multimediaCiudadesCopropiedades.Count == 0)
    {
        return NotFound();
    }

    // Devolvemos la lista de multimedia con ubicación "carrusel"
    return multimediaCiudadesCopropiedades;
}
        
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// GET: api/Multimedias/propiedadesporciudad/{ciudad}
// GET: api/Multimedias/propiedadesporciudad/{ciudad}
[HttpGet("propiedadesporciudad/{ciudad}")]
public async Task<ActionResult<IEnumerable<Multimedia>>> GetPropiedadesPorCiudad(string ciudad)
{
    if (string.IsNullOrEmpty(ciudad))
    {
        return BadRequest("La ciudad es requerida.");
    }

    

    var propiedades = await _context.Multimedias
        .Where(m => m.Ubicacion == ciudad)
        .ToListAsync();

    if (propiedades == null || propiedades.Count == 0)
    {
        return NotFound($"No se encontraron propiedades para {ciudad}");
    }

    return propiedades;
}



////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private bool MultimediaExists(int id)
        {
            return _context.Multimedias.Any(e => e.Id == id);
        }
    }
}
