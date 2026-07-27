using Microsoft.AspNetCore.Mvc;
using UNIPASS.Models;
using UNIPASS.Services;

namespace UNIPASS.Controllers
{
    public class AsistenciaController : Controller
    {
        private readonly UsuarioService _usuarioService;
        private readonly GrupoService _grupoService;
        private readonly MateriaService _materiaService;
        private readonly AsistenciaService _asistenciaService;

        public AsistenciaController(
            UsuarioService usuarioService,
            GrupoService grupoService,
            MateriaService materiaService,
            AsistenciaService asistenciaService)
        {
            _usuarioService = usuarioService;
            _grupoService = grupoService;
            _materiaService = materiaService;
            _asistenciaService = asistenciaService;
        }

        [HttpGet]
        public IActionResult Registrar(int idMateria, int idGrupo)
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            var materia = _materiaService.ObtenerMateriaPorId(idMateria);
            var grupo = _grupoService.ObtenerGrupoPorId(idGrupo);
            var alumnos = _usuarioService.ObtenerAlumnosPorGrupo(idGrupo);

            var model = new AsistenciaRegistrarViewModel
            {
                ID_MATERIA = idMateria,
                ID_GRUPO = idGrupo,
                NombreMateria = materia?.NombreMateria ?? "",
                NombreGrupo = grupo?.NombreGrupo ?? "",
                Fecha = DateTime.Today,
                Alumnos = alumnos
            };

            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.Matricula = HttpContext.Session.GetString("Matricula");

            return View(model);
        }

        [HttpGet]
        public IActionResult Historial(int idMateria, int idGrupo)
        {
            var fechas = _asistenciaService.ObtenerFechasAsistencia(
                        idMateria,
                        idGrupo);

            ViewBag.IdMateria = idMateria;
            ViewBag.IdGrupo = idGrupo;

            return View(fechas);
        }

        [HttpGet]
        public IActionResult EditarFecha(int idMateria, int idGrupo, DateTime fecha)
        {
            var materia = _materiaService.ObtenerMateriaPorId(idMateria);
            var grupo = _grupoService.ObtenerGrupoPorId(idGrupo);
            var alumnos = _usuarioService.ObtenerAlumnosPorGrupo(idGrupo);
            var presentes = _asistenciaService.ObtenerAlumnosPresentes(idMateria, idGrupo, fecha);

            var model = new AsistenciaRegistrarViewModel
            {
                ID_MATERIA = idMateria,
                ID_GRUPO = idGrupo,
                NombreMateria = materia?.NombreMateria ?? "",
                NombreGrupo = grupo?.NombreGrupo ?? "",
                Fecha = fecha,
                Alumnos = alumnos,
                AlumnosPresentes = presentes
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Registrar(int idMateria, int idGrupo, DateTime fecha, int[] alumnosPresentes)
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            var alumnos = _usuarioService.ObtenerAlumnosPorGrupo(idGrupo);

            foreach (var alumno in alumnos)
            {
                bool asistio = alumnosPresentes.Contains(alumno.ID_USUARIO);
                _asistenciaService.GuardarAsistencia(alumno.ID_USUARIO, idMateria, fecha, asistio);
            }

            return RedirectToAction("Index", "Grupo", new { idMateria = idMateria });
        }

        [HttpPost]
        public IActionResult GuardarEdicion(int idMateria, int idGrupo, DateTime fecha, int[] alumnosPresentes)
        {
            var alumnos = _usuarioService.ObtenerAlumnosPorGrupo(idGrupo);

            foreach (var alumno in alumnos)
            {
                bool asistio = alumnosPresentes.Contains(alumno.ID_USUARIO);

                _asistenciaService.GuardarAsistencia(alumno.ID_USUARIO,idMateria, fecha, asistio);
            }

            return RedirectToAction("Historial",
                new
                {
                    idMateria,
                    idGrupo
                });
        }

        public IActionResult EstadoGrupo(int idMateria, int idGrupo)
        {
            if (HttpContext.Session.GetString("Rol") != "Profesor")
                return RedirectToAction("Login", "Account");

            var estadoGrupo = _asistenciaService.ObtenerEstadoGrupo(idGrupo, idMateria);

            ViewBag.IdMateria = idMateria;
            ViewBag.IdGrupo = idGrupo;

            return View(estadoGrupo);
        }
    }
}