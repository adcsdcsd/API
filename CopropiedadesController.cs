using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CopropiedadModel;

namespace royal
{
    public class CopropiedadesController : Controller
    {
        private readonly RoyalData _context;

        public CopropiedadesController(RoyalData context)
        {
            _context = context;
        }

        // GET: Copropiedades
        public async Task<IActionResult> Index()
        {
            return View(await _context.Copropiedades.ToListAsync());
        }

        // GET: Copropiedades/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var copropiedad = await _context.Copropiedades
                .FirstOrDefaultAsync(m => m.Id == id);
            if (copropiedad == null)
            {
                return NotFound();
            }

            return View(copropiedad);
        }

        // GET: Copropiedades/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Copropiedades/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Ubicacion,Foto1,Foto2,Foto3,Foto4,Foto5,Descripcion")] Copropiedad copropiedad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(copropiedad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(copropiedad);
        }

        // GET: Copropiedades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var copropiedad = await _context.Copropiedades.FindAsync(id);
            if (copropiedad == null)
            {
                return NotFound();
            }
            return View(copropiedad);
        }

        // POST: Copropiedades/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ubicacion,Foto1,Foto2,Foto3,Foto4,Foto5,Descripcion")] Copropiedad copropiedad)
        {
            if (id != copropiedad.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(copropiedad);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CopropiedadExists(copropiedad.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(copropiedad);
        }

        // GET: Copropiedades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var copropiedad = await _context.Copropiedades
                .FirstOrDefaultAsync(m => m.Id == id);
            if (copropiedad == null)
            {
                return NotFound();
            }

            return View(copropiedad);
        }

        // POST: Copropiedades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var copropiedad = await _context.Copropiedades.FindAsync(id);
            if (copropiedad != null)
            {
                _context.Copropiedades.Remove(copropiedad);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CopropiedadExists(int id)
        {
            return _context.Copropiedades.Any(e => e.Id == id);
        }
    }
}
