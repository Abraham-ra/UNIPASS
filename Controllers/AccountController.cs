//Abraham Romero Aguilar
//08/07/2026

using UNIPASS.Models;
using UNIPASS.Services;
using Microsoft.AspNetCore.Mvc;

namespace UNIPASS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = _authService.ObtenerRolUsuario(model.Matricula, model.Password);

            if (usuario != null)
            {

                HttpContext.Session.SetInt32("ID_USUARIO", usuario.ID_USUARIO);
                HttpContext.Session.SetInt32("ID_GRUPO", usuario.ID_GRUPO);
                HttpContext.Session.SetString("Nombre", usuario.Nombre);
                HttpContext.Session.SetString("Matricula", model.Matricula);
                HttpContext.Session.SetString("Rol", usuario.Rol);

                if (usuario.Rol == "Profesor")
                    return RedirectToAction("Index", "Profesor");

                if (usuario.Rol == "Alumno")
                    return RedirectToAction("Index", "Alumno");
            }

            return RedirectToAction("Error");
        }

        public IActionResult Welcome()
        {
            ViewBag.Matricula = TempData["Matricula"];
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}