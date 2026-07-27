using Microsoft.AspNetCore.Mvc;
using UNIPASS.Services;

namespace UNIPASS.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly AsistenciaService _asistenciaService;
        private readonly MateriaService _materiaService;

        public AlumnoController(MateriaService materiaService, AsistenciaService asistenciaService)
        {
            _materiaService = materiaService;
            _asistenciaService = asistenciaService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") != "Alumno")
                return RedirectToAction("Login", "Account");

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.Matricula = HttpContext.Session.GetString("Matricula");
            return View();
        }

        public IActionResult MisMaterias()
        {
            if (HttpContext.Session.GetString("Rol") != "Alumno")
                return RedirectToAction("Login", "Account");

            int idGrupo = HttpContext.Session.GetInt32("ID_GRUPO") ?? 0;
            var materias = _materiaService.ObtenerMateriasAlumno(idGrupo);

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            return View(materias);
        }

        public IActionResult VerAsistencias(int idMateria)
        {
            if (HttpContext.Session.GetString("Rol") != "Alumno")
                return RedirectToAction("Login", "Account");

            string matricula = HttpContext.Session.GetString("Matricula") ?? "";
            var asistencias = _asistenciaService.ObtenerAsistenciasAlumnoPorMateria(matricula, idMateria);
            var materia = _materiaService.ObtenerMateriaPorId(idMateria);
           
            ViewBag.NombreMateria = materia?.NombreMateria;
            ViewBag.Porcentaje = _asistenciaService.ObtenerPorcentajeAsistencia(matricula, idMateria);
            ViewBag.Faltas = _asistenciaService.ObtenerTotalFaltas(matricula, idMateria);

            return View(asistencias);
        }
    }
}