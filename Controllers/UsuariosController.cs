/*
╔══════════════════════════════════════════════════════════════╗
║               UNIVERSIDAD UNIMEX                            ║
║                                                             ║
║ Alumno   : Juan Carlos Prado Torres                         ║
║ Modalidad: Sabatino                                         ║
║ Materia  : Programación                                     ║
║ Proyecto : CRUD de Usuarios ASP.NET MVC con MySQL           ║
║ Fecha    : Julio 2026                                       ║
╚══════════════════════════════════════════════════════════════╝
*/

using APP_PRUEBA.Models;
using APP_PRUEBA.Services;
using Microsoft.AspNetCore.Mvc;

namespace APP_PRUEBA.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // Mostrar lista de usuarios
        public IActionResult Index()
        {
            List<Usuario> usuarios = _usuarioService.ObtenerUsuarios();

            return View(usuarios);
        }

        // Mostrar formulario para crear usuario
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // Guardar usuario nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            _usuarioService.AgregarUsuario(usuario);

            return RedirectToAction(nameof(Index));
        }

        // Mostrar formulario para editar usuario
        [HttpGet]
        public IActionResult Editar(int id)
        {
            Usuario usuario = _usuarioService.ObtenerUsuarioPorId(id);

            if (usuario == null || usuario.Id == 0)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // Guardar cambios del usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            _usuarioService.EditarUsuario(usuario);

            return RedirectToAction(nameof(Index));
        }

        // Eliminar usuario
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            _usuarioService.EliminarUsuario(id);

            return RedirectToAction(nameof(Index));
        }
    }
}