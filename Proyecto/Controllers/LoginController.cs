using BiblioSmart.Data;
using BiblioSmart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioSmart.Controllers
{
    public class LoginController : Controller
    {
        private readonly BiblioContext _context;

        public LoginController(BiblioContext context)
        {
            _context = context;
        }

        // =========================
        // MOSTRAR LOGIN
        // =========================
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usuario") != null)
            {
                return RedirectToAction(
                    "Index",
                    "Home");
            }

            return View();
        }

        // =========================
        // VALIDAR LOGIN
        // =========================
        [HttpPost]
        public async Task<IActionResult> Index(
            string correo,
            string password)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Correo == correo &&
                    u.Password == password);

            if (usuario != null)
            {
                HttpContext.Session.SetString(
                    "Usuario",
                    usuario.Nombre);

                HttpContext.Session.SetString(
                    "Correo",
                    usuario.Correo);

                HttpContext.Session.SetString(
                    "Rol",
                    usuario.Rol);

                TempData["Mensaje"] =
                    "Bienvenido " + usuario.Nombre;

                return RedirectToAction(
                    "Index",
                    "Home");
            }

            ViewBag.Error =
                "Correo o contraseña incorrectos";

            return View();
        }

        // =========================
        // MOSTRAR REGISTRO
        // =========================
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("Usuario") != null)
            {
                return RedirectToAction(
                    "Index",
                    "Home");
            }

            return View();
        }

        // =========================
        // REGISTRAR USUARIO
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                // VALIDAR CORREO
                bool existe = await _context.Usuarios
                    .AnyAsync(u =>
                        u.Correo == usuario.Correo);

                if (existe)
                {
                    ViewBag.Error =
                        "El correo ya está registrado.";

                    return View(usuario);
                }

                // FORZAR ROL USUARIO
                usuario.Rol = "Usuario";

                // GUARDAR USUARIO
                _context.Usuarios.Add(usuario);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Usuario registrado correctamente.";

                return RedirectToAction("Index");
            }

            return View(usuario);
        }

        // =========================
        // CERRAR SESIÓN
        // =========================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            TempData["Mensaje"] =
                "Sesión cerrada correctamente.";

            return RedirectToAction(
                "Index",
                "Login");
        }
    }
}