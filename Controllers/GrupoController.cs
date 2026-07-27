using Microsoft.AspNetCore.Mvc;
using UNIPASS.Services;

namespace UNIPASS.Controllers
{
    public class GrupoController : Controller
    {
        private readonly GrupoService _grupoService;
        private readonly MateriaService _materiaService;

        public GrupoController(GrupoService grupoService, MateriaService materiaService)
        {
            _grupoService = grupoService;
            _materiaService = materiaService;
        }

        public IActionResult Index(int idMateria)
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.Matricula = HttpContext.Session.GetString("Matricula");
            ViewBag.IdMateria = idMateria;

            var materia = _materiaService.ObtenerMateriaPorId(idMateria);
            ViewBag.NombreMateria = materia?.NombreMateria;

            var grupos = _grupoService.ObtenerGruposPorMateria(idMateria);
            return View(grupos);
        }
    }
}