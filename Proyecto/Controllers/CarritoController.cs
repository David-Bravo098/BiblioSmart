using BiblioSmart.Data;
using BiblioSmart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace BiblioSmart.Controllers
{
    public class CarritoController : Controller
    {
        private readonly BiblioContext _context;

        public CarritoController(BiblioContext context)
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
        // VER CARRITO
        // =========================
        public IActionResult Index()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var carrito = ObtenerCarrito();

            return View(carrito);
        }

        // =========================
        // AGREGAR AL CARRITO
        // =========================
        public async Task<IActionResult> Agregar(int id)
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var libro = await _context.Libros
                .FirstOrDefaultAsync(l => l.Id == id);

            if (libro == null)
            {
                return NotFound();
            }

            var carrito = ObtenerCarrito();

            var itemExistente = carrito
                .FirstOrDefault(c => c.LibroId == id);

            if (itemExistente != null)
            {
                // VALIDAR STOCK
                if (itemExistente.Cantidad < libro.Stock)
                {
                    itemExistente.Cantidad++;
                }
                else
                {
                    TempData["Error"] =
                        "No hay más stock disponible.";

                    return RedirectToAction(
                        "Index",
                        "Libro");
                }
            }
            else
            {
                carrito.Add(new CarritoItem
                {
                    LibroId = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    ImagenUrl = libro.ImagenUrl,
                    Cantidad = 1
                });
            }

            GuardarCarrito(carrito);

            TempData["Mensaje"] =
                "Libro agregado al carrito.";

            return RedirectToAction(
                "Index",
                "Libro");
        }

        // =========================
        // ELIMINAR DEL CARRITO
        // =========================
        public IActionResult Eliminar(int id)
        {
            var carrito = ObtenerCarrito();

            var item = carrito
                .FirstOrDefault(c => c.LibroId == id);

            if (item != null)
            {
                carrito.Remove(item);

                GuardarCarrito(carrito);
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // SOLICITAR LIBROS
        // =========================
        public async Task<IActionResult> Solicitar()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            var carrito = ObtenerCarrito();

            if (carrito.Count == 0)
            {
                TempData["Error"] =
                    "El carrito está vacío.";

                return RedirectToAction(nameof(Index));
            }

            string usuarioActual =
                HttpContext.Session.GetString("Usuario");

            foreach (var item in carrito)
            {
                var libro = await _context.Libros
                    .FindAsync(item.LibroId);

                if (libro != null)
                {
                    for (int i = 0; i < item.Cantidad; i++)
                    {
                        if (libro.Stock > 0)
                        {
                            libro.Stock--;

                            var prestamo = new Prestamo
                            {
                                LibroId = libro.Id,
                                FechaPrestamo = DateTime.Now,
                                UsuarioNombre = usuarioActual
                            };

                            _context.Prestamos.Add(prestamo);
                        }
                    }

                    _context.Entry(libro).State =
                        EntityState.Modified;
                }
            }

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Carrito");

            TempData["Mensaje"] =
                "Libros solicitados correctamente.";

            return RedirectToAction(
                "Index",
                "Prestamo");
        }

        // =========================
        // OBTENER CARRITO
        // =========================
        private List<CarritoItem> ObtenerCarrito()
        {
            var carritoJson =
                HttpContext.Session.GetString("Carrito");

            if (string.IsNullOrEmpty(carritoJson))
            {
                return new List<CarritoItem>();
            }

            return JsonSerializer.Deserialize<List<CarritoItem>>(
                carritoJson) ?? new List<CarritoItem>();
        }

        // =========================
        // GUARDAR CARRITO
        // =========================
        private void GuardarCarrito(
            List<CarritoItem> carrito)
        {
            HttpContext.Session.SetString(
                "Carrito",
                JsonSerializer.Serialize(carrito));
        }
    }
}