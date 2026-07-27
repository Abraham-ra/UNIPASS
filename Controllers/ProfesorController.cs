using Microsoft.AspNetCore.Mvc;

namespace UNIPASS.Controllers
{
    public class ProfesorController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.Matricula = HttpContext.Session.GetString("Matricula");
            return View();
        }
    }
}
