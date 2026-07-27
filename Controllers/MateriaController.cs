using Microsoft.AspNetCore.Mvc;
using UNIPASS.Services;

namespace UNIPASS.Controllers
{
    public class MateriaController : Controller
    {
        private readonly MateriaService _materiaService;

        public MateriaController(MateriaService materiaService)
        {
            _materiaService = materiaService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");

            int idUsuario = HttpContext.Session.GetInt32("ID_USUARIO")?? 0;
            var materias = _materiaService.ObtenerMateriasProfesor(idUsuario);

            return View(materias);
        }
    }
}