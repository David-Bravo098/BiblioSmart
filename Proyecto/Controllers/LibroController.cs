using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using BiblioSmart.Data;
using BiblioSmart.Models;

namespace BiblioSmart.Controllers
{
    public class LibroController : Controller
    {
        private readonly BiblioContext _context;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public LibroController(
            BiblioContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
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
            return HttpContext.Session.GetString("Rol")
                == "Admin";
        }

        // =========================
        // LISTAR LIBROS
        // =========================
        public async Task<IActionResult> Index()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var libros = await _context.Libros
                .Include(l => l.Categoria)
                .ToListAsync();

            return View(libros);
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
                return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(
                    m => m.Id == id);

            if (libro == null)
                return NotFound();

            return View(libro);
        }

        // =========================
        // MOSTRAR CREAR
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

            ViewBag.Categorias =
                new SelectList(
                    _context.Categorias,
                    "Id",
                    "Nombre");

            return View();
        }

        // =========================
        // GUARDAR LIBRO
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Libro libro,
            IFormFile imagen)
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

            // SUBIR IMAGEN
            if (imagen != null)
            {
                string carpeta = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "imagenes");

                if (!Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }

                string nombreArchivo =
                    Guid.NewGuid().ToString()
                    + "_"
                    + imagen.FileName;

                string rutaCompleta =
                    Path.Combine(
                        carpeta,
                        nombreArchivo);

                using (var stream =
                    new FileStream(
                        rutaCompleta,
                        FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }

                libro.ImagenUrl =
                    "/imagenes/" + nombreArchivo;
            }

            if (ModelState.IsValid)
            {
                _context.Add(libro);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Libro creado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias =
                new SelectList(
                    _context.Categorias,
                    "Id",
                    "Nombre",
                    libro.CategoriaId);

            return View(libro);
        }

        // =========================
        // MOSTRAR EDITAR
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
                return NotFound();

            var libro =
                await _context.Libros.FindAsync(id);

            if (libro == null)
                return NotFound();

            ViewBag.Categorias =
                new SelectList(
                    _context.Categorias,
                    "Id",
                    "Nombre",
                    libro.CategoriaId);

            return View(libro);
        }

        // =========================
        // ACTUALIZAR LIBRO
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Libro libro,
            IFormFile? imagen)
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

            if (id != libro.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // SI SUBEN NUEVA IMAGEN
                    if (imagen != null)
                    {
                        string carpeta = Path.Combine(
                            _webHostEnvironment.WebRootPath,
                            "imagenes");

                        if (!Directory.Exists(carpeta))
                        {
                            Directory.CreateDirectory(carpeta);
                        }

                        string nombreArchivo =
                            Guid.NewGuid().ToString()
                            + "_"
                            + imagen.FileName;

                        string rutaCompleta =
                            Path.Combine(
                                carpeta,
                                nombreArchivo);

                        using (var stream =
                            new FileStream(
                                rutaCompleta,
                                FileMode.Create))
                        {
                            await imagen.CopyToAsync(stream);
                        }

                        libro.ImagenUrl =
                            "/imagenes/" + nombreArchivo;
                    }

                    _context.Update(libro);

                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "Libro actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Libros.Any(
                        e => e.Id == libro.Id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias =
                new SelectList(
                    _context.Categorias,
                    "Id",
                    "Nombre",
                    libro.CategoriaId);

            return View(libro);
        }

        // =========================
        // MOSTRAR ELIMINAR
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

                return RedirectToAction(nameof(Index));
            }

            if (id == null)
                return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(
                    m => m.Id == id);

            if (libro == null)
                return NotFound();

            return View(libro);
        }

        // =========================
        // ELIMINAR LIBRO
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(int id)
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
                var libro =
                    await _context.Libros.FindAsync(id);

                if (libro != null)
                {
                    _context.Libros.Remove(libro);

                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] =
                        "Libro eliminado correctamente.";
                }
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "No se puede eliminar el libro porque tiene préstamos asociados.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}