using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioSmart.Data;
using BiblioSmart.Models;

namespace BiblioSmart.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly BiblioContext _context;

        public CategoriasController(BiblioContext context)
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
        // LISTAR CATEGORÍAS
        // =========================
        public async Task<IActionResult> Index()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            return View(await _context.Categorias.ToListAsync());
        }

        // =========================
        // DETALLES
        // =========================
        public async Task<IActionResult> Details(int? id)
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // =========================
        // FORMULARIO CREAR
        // =========================
        public IActionResult Create()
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

                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        // =========================
        // GUARDAR CATEGORÍA
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Categoria categoria)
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

                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                _context.Add(categoria);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Categoría creada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            return View(categoria);
        }

        // =========================
        // FORMULARIO EDITAR
        // =========================
        public async Task<IActionResult> Edit(int? id)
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

                return RedirectToAction(nameof(Index));
            }

            if (id == null)
            {
                return NotFound();
            }

            var categoria =
                await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // =========================
        // ACTUALIZAR CATEGORÍA
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Categoria categoria)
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

                return RedirectToAction(nameof(Index));
            }

            if (id != categoria.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoria);

                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "Categoría actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaExiste(categoria.Id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(categoria);
        }

        // =========================
        // MOSTRAR ELIMINAR
        // =========================
        public async Task<IActionResult> Delete(
            int? id)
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

                return RedirectToAction(nameof(Index));
            }

            if (id == null)
            {
                return NotFound();
            }

            var categoria = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // =========================
        // ELIMINAR CATEGORÍA
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id)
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

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var categoria =
                    await _context.Categorias.FindAsync(id);

                if (categoria != null)
                {
                    _context.Categorias.Remove(categoria);

                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "Categoría eliminada correctamente.";
                }
            }
            catch
            {
                TempData["Error"] =
                    "No se puede eliminar la categoría porque tiene libros asociados.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // VALIDAR EXISTENCIA
        // =========================
        private bool CategoriaExiste(int id)
        {
            return _context.Categorias
                .Any(c => c.Id == id);
        }
    }
}