using Microsoft.AspNetCore.Mvc;

namespace TuProyecto.Controllers
{
    public class AdminController : Controller
    {
        private const string usuarioAdmin = "";
        private const string passwordAdmin = "";

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string usuario, string password)
        {
            if (usuario == usuarioAdmin && password == passwordAdmin)
            {
                return RedirectToAction("Panel");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        public IActionResult Panel()
        {
            return View();
        }
    }
}
