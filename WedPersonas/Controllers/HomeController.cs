using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WedPersonas.Models;

namespace WedPersonas.Controllers
{
		public class HomeController : Controller
		{
				[HttpGet]
				public IActionResult Index()
				{
						return View();
				}

				// POST: /Home/Login
				// Flujo simple: Index -> Login -> Persona/Index
				// Valida la contrasena simple ("admin123") sin validacion de correo
				[HttpPost]
				public IActionResult Login(string correo, string password)
				{
						if (password == "admin123")
						{
								return RedirectToAction("Index", "Persona");
						}

						ViewBag.Error = "Contraseña incorrecta";
						ViewBag.Correo = correo;
						return View("Index");
				}

				// Soporte para envio directo POST a /Home/Index
				[HttpPost]
				public IActionResult Index(string correo, string password)
				{
						return Login(correo, password);
				}

				public IActionResult Privacy()
				{
						return View();
				}

				[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
				public IActionResult Error()
				{
						return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
				}
		}
}
