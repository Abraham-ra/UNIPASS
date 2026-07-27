using UNIPASS.Models;
using UNIPASS.Services;
using Microsoft.AspNetCore.Mvc;

namespace UNIPASS.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public IActionResult agregaUsuario()
        {
            return View();
        }

        [HttpPost]
        public IActionResult agregaUsuario(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            _usuarioService.CrearUsuario(usuario);
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var usuarios = _usuarioService.ObtenerUsuarios();

            return View(usuarios);
        }

        public IActionResult Editar(int id)
        {
            var usuario = _usuarioService.ObtenerUsuarioPorId(id);

            if (usuario == null)
            {
                return Content($"No se encontró el usuario con ID {id}");
            }

            return View(usuario);
        }

        [HttpPost]
        public IActionResult Editar(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            _usuarioService.ActualizarUsuario(usuario);
            return RedirectToAction("Index");
        }

        public IActionResult Eliminar(int id)
        {
            _usuarioService.EliminarUsuario(id);

            return RedirectToAction("Index");
        }
    }
}