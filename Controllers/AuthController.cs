using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace practica_PublicacionWeb_PS3.Controllers
{
    public class AuthController : Controller
    {
        // Lista de usuarios y contraseñas
        private readonly Dictionary<string, string> users = new Dictionary<string, string>
        {
            { "admin", "1234" },
            { "luis", "123" }
        };

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Verificamos si el usuario existe y la contraseña coincide
            if (users.ContainsKey(username) && users[username] == password)
            {
                return RedirectToAction("Welcome", new { name = username });
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        public IActionResult Welcome(string name)
        {
            ViewBag.UserName = name;
            return View();
        }
    }
}
