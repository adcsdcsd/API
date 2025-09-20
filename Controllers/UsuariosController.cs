using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsuarioModel;

namespace UsuariosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly RoyalData _context;

        public UsuariosController(RoyalData context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuari()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuari(int id)
        {
            var usuari = await _context.Usuarios.FindAsync(id);

            if (usuari == null)
            {
                return NotFound();
            }

            return usuari;
        }

        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuari(int id, Usuario usuari)
        {
            if (id != usuari.Id)
            {
                return BadRequest();
            }

            _context.Entry(usuari).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuariExists(id))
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

        // POST: api/Usuarios
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuari(Usuario usuari)
        {
            _context.Usuarios.Add(usuari);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUsuari", new { id = usuari.Id }, usuari);
        }

        // DELETE: api/Usuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuari(int id)
        {
            var usuari = await _context.Usuarios.FindAsync(id);
            if (usuari == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuari);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Nuevo método de login
        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            // Buscar al usuario en la base de datos por correo electrónico
            var user = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Cedula == loginRequest.Cedula);

            if (user == null)
            {
                // Si no se encuentra el usuario, se devuelve un error
                return Unauthorized("Correo o contraseña incorrectos.");
            }

            // Verificar si la contraseña es correcta
            if (user.Password != loginRequest.Password)
            {
                // Si la contraseña no es correcta
                return Unauthorized("Correo o contraseña incorrectos.");
            }

            // Si las credenciales son correctas, devolver un mensaje de éxito
            return Ok(new { Message = "Login exitoso", User = user });
        }

        private bool UsuariExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }

    // DTO para la solicitud de login
    public class LoginRequest
    {
        public string ? Cedula { get; set; }
        public string ? Password { get; set; }
    }
}
