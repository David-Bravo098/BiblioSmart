using BiblioSmart.Data;
using BiblioSmart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proyecto.Models;

namespace BiblioSmart.Controllers
{
    public class PrestamoController : Controller
    {
        private readonly BiblioContext _context;

    public PrestamoController(BiblioContext context)
        {
            _context = context;
        }

        // GET: Prestamo
        public async Task<IActionResult> Index()
        {
            var prestamos = _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Estudiante);

            return View(await prestamos.ToListAsync());
        }

        // GET: Prestamo/Create
        public IActionResult Create()
        {
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo");
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre");
            return View();
        }

        // POST: Prestamo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Prestamo prestamo)
        {
            var libro = await _context.Libros.FindAsync(prestamo.LibroId);

            if (libro == null)
            {
                ModelState.AddModelError("", "Libro no válido");
            }
            else if (libro.Stock <= 0)
            {
                ModelState.AddModelError("", "No hay stock disponible para este libro");
            }

            if (ModelState.IsValid)
            {
                prestamo.FechaPrestamo = DateTime.Now;

                // 🔥 DESCONTAR STOCK
                libro.Stock--;

                _context.Prestamos.Add(prestamo);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);

            return View(prestamo);
        }

        // GET: Prestamo/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);

            return View(prestamo);
        }

        // POST: Prestamo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Prestamo prestamo)
        {
            if (id != prestamo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(prestamo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            ViewData["EstudianteId"] = new SelectList(_context.Estudiantes, "Id", "Nombre", prestamo.EstudianteId);

            return View(prestamo);
        }

        // GET: Prestamo/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Estudiante)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (prestamo == null) return NotFound();

            return View(prestamo);
        }

        // POST: Prestamo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestamo != null)
            {
                // 🔥 DEVOLVER STOCK AUTOMÁTICAMENTE
                prestamo.Libro.Stock++;

                _context.Prestamos.Remove(prestamo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }


}
