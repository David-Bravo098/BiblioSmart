using BiblioSmart.Data;
using BiblioSmart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BiblioSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly BiblioContext _context;

        public HomeController(BiblioContext context)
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
        // INICIO
        // =========================
        public async Task<IActionResult> Index()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            // ROL DEL USUARIO
            ViewBag.Rol =
                HttpContext.Session.GetString("Rol");

            // SOLO ADMIN VE ESTADÍSTICAS
            if (ViewBag.Rol == "Admin")
            {
                ViewBag.TotalLibros =
                    await _context.Libros.CountAsync();

                ViewBag.TotalCategorias =
                    await _context.Categorias.CountAsync();

                ViewBag.TotalUsuarios =
                    await _context.Usuarios.CountAsync();

                ViewBag.PrestamosActivos =
                    await _context.Prestamos
                        .Where(p => p.FechaDevolucion == null)
                        .CountAsync();
            }

            return View();
        }

        // =========================
        // PRIVACIDAD
        // =========================
        public IActionResult Privacy()
        {
            if (!UsuarioLogueado())
            {
                return RedirectToAction(
                    "Index",
                    "Login");
            }

            return View();
        }

        // =========================
        // ERROR
        // =========================
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId =
                    Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
            });
        }
    }
}