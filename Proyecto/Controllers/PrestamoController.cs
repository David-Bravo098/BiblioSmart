using BiblioSmart.Data;
using BiblioSmart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BiblioSmart.Controllers
{
    public class PrestamoController : Controller
    {
        private readonly BiblioContext _context;

        public PrestamoController(BiblioContext context)
        {
            _context = context;
        }

        // =========================
        // VALIDAR SESIÓN
        // =========================
        private bool UsuarioLogueado()
        {
            return !string.IsNullOrEmpty(
                HttpContext.Session.GetString("Usuario"));
        }

        // =========================
        // VALIDAR ADMIN
        // =========================
        private bool EsAdmin()
        {
            return HttpContext.Session
                .GetString("Rol") == "Admin";
        }

        // =========================
        // TODOS LOS PRÉSTAMOS (ADMIN)
        // =========================
        public async Task<IActionResult> Index()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            if (!EsAdmin())
            {
                TempData["Error"] =
                    "No tienes permisos.";

                return RedirectToAction(
                    "MisPrestamos");
            }

            var prestamos = await _context.Prestamos
                .Include(p => p.Libro)
                .ToListAsync();

            return View(prestamos);
        }

        // =========================
        // MIS PRÉSTAMOS
        // =========================
        public async Task<IActionResult> MisPrestamos()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            string usuarioActual =
                HttpContext.Session.GetString("Usuario");

            var prestamos = await _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.UsuarioNombre == usuarioActual)
                .ToListAsync();

            return View(prestamos);
        }

        // =========================
        // CREAR PRÉSTAMO
        // =========================
        public async Task<IActionResult> Create(
            int libroId)
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var libro = await _context.Libros
                .FindAsync(libroId);

            if (libro == null)
            {
                return NotFound();
            }

            if (libro.Stock <= 0)
            {
                TempData["Error"] =
                    "No hay stock disponible.";

                return RedirectToAction(
                    "Index",
                    "Libro");
            }

            var prestamo = new Prestamo
            {
                LibroId = libro.Id,
                FechaPrestamo = DateTime.Now,
                UsuarioNombre =
                    HttpContext.Session.GetString("Usuario")
            };

            libro.Stock--;

            _context.Update(libro);

            _context.Prestamos.Add(prestamo);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Préstamo solicitado correctamente.";

            return RedirectToAction(
                "MisPrestamos");
        }

        // =========================
        // ELIMINAR PRÉSTAMO
        // =========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            if (!EsAdmin())
            {
                TempData["Error"] =
                    "No tienes permisos.";

                return RedirectToAction(
                    "MisPrestamos");
            }

            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(
                    p => p.Id == id);

            if (prestamo == null)
            {
                return NotFound();
            }

            return View(prestamo);
        }

        // =========================
        // CONFIRMAR ELIMINAR
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(int id)
        {
            if (!EsAdmin())
            {
                return RedirectToAction(
                    "MisPrestamos");
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(
                    p => p.Id == id);

            if (prestamo != null)
            {
                if (prestamo.Libro != null)
                {
                    prestamo.Libro.Stock++;

                    _context.Update(prestamo.Libro);
                }

                _context.Prestamos.Remove(prestamo);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Préstamo eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }
        // =========================
        // DEVOLVER LIBRO
        // =========================
        public async Task<IActionResult> Devolver(int id)
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            if (!EsAdmin())
            {
                TempData["Error"] =
                    "No tienes permisos.";

                return RedirectToAction(
                    "MisPrestamos");
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(
                    p => p.Id == id);

            if (prestamo == null)
            {
                return NotFound();
            }

            // EVITAR DEVOLVER DOS VECES
            if (prestamo.FechaDevolucion != null)
            {
                TempData["Error"] =
                    "Este libro ya fue devuelto.";

                return RedirectToAction(nameof(Index));
            }

            // FECHA DEVOLUCIÓN
            prestamo.FechaDevolucion =
                DateTime.Now;

            // AUMENTAR STOCK
            if (prestamo.Libro != null)
            {
                prestamo.Libro.Stock++;

                _context.Update(prestamo.Libro);
            }

            _context.Update(prestamo);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Libro devuelto correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }

}