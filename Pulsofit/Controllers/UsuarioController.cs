using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pulsofit.DAL;
using Pulsofit.Models.ViewModels;

namespace Pulsofit.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioDAL _usuarioDAL;
        private readonly RolDAL _rolDAL;

        public UsuarioController(UsuarioDAL usuarioDAL, RolDAL rolDAL)
        {
            _usuarioDAL = usuarioDAL;
            _rolDAL = rolDAL;
        }

        // GET: Login
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                if (_usuarioDAL.ValidarUsuario(model.Username, model.Password))
                {
                    var usuario = _usuarioDAL.ObtenerPorUsername(model.Username);
                    HttpContext.Session.SetString("UsuarioLogueado", model.Username);
                    HttpContext.Session.SetString("RolUsuario", usuario?.NombreRol ?? "");
                    HttpContext.Session.SetInt32("IdUsuario", usuario?.Id ?? 0);
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Error = "Usuario o contraseña incorrectos";
            }
            catch
            {
                ViewBag.Error = "Error al conectar con la base de datos";
            }
            return View(model);
        }

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // GET: Lista de usuarios
        public IActionResult Lista()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            var usuarios = _usuarioDAL.ListarUsuarios();
            return View(usuarios);
        }

        // GET: Registro nuevo usuario
        public IActionResult Registro()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            CargarRoles();
            return View();
        }

        // POST: Registro nuevo usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registro(RegistroViewModel model)
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                CargarRoles();
                return View(model);
            }

            if (_usuarioDAL.ExisteUsuario(model.Username))
            {
                ModelState.AddModelError("Username", "Ese nombre de usuario ya existe");
                CargarRoles();
                return View(model);
            }

            try
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(model.Password);
                _usuarioDAL.InsertarUsuario(model.Username, hash, model.RolId);
                TempData["Exito"] = $"Usuario '{model.Username}' creado correctamente";
                return RedirectToAction("Lista");
            }
            catch
            {
                ModelState.AddModelError("", "Error al guardar el usuario");
                CargarRoles();
                return View(model);
            }
        }

        // GET: Editar usuario
        public IActionResult Editar(int id)
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            var usuario = _usuarioDAL.ObtenerPorId(id);
            if (usuario == null) return NotFound();

            var vm = new RegistroViewModel
            {
                Username = usuario.NombreUsuario,
                RolId = usuario.RolId
            };
            ViewBag.UsuarioId = id;
            CargarRoles();
            return View(vm);
        }

        // POST: Editar usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, RegistroViewModel model)
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            // Para edición, Password no es obligatorio (solo si quiere cambiarlo)
            ModelState.Remove("Password");
            ModelState.Remove("ConfirmPassword");

            if (!ModelState.IsValid)
            {
                ViewBag.UsuarioId = id;
                CargarRoles();
                return View(model);
            }

            if (_usuarioDAL.ExisteUsuario(model.Username, id))
            {
                ModelState.AddModelError("Username", "Ese nombre de usuario ya existe");
                ViewBag.UsuarioId = id;
                CargarRoles();
                return View(model);
            }

            try
            {
                _usuarioDAL.ActualizarUsuario(id, model.Username, model.RolId);
                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    string hash = BCrypt.Net.BCrypt.HashPassword(model.Password);
                    _usuarioDAL.ActualizarPassword(id, hash);
                }
                TempData["Exito"] = "Usuario actualizado correctamente";
                return RedirectToAction("Lista");
            }
            catch
            {
                ModelState.AddModelError("", "Error al actualizar el usuario");
                ViewBag.UsuarioId = id;
                CargarRoles();
                return View(model);
            }
        }

        // POST: Eliminar usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index");

            // No permitir eliminar el propio usuario logueado
            if (HttpContext.Session.GetInt32("IdUsuario") == id)
            {
                TempData["Error"] = "No podés eliminar tu propio usuario";
                return RedirectToAction("Lista");
            }

            _usuarioDAL.EliminarUsuario(id);
            TempData["Exito"] = "Usuario eliminado correctamente";
            return RedirectToAction("Lista");
        }

        private void CargarRoles()
        {
            var roles = _rolDAL.ListarRoles();
            ViewBag.Roles = new SelectList(roles, "Id", "Nombre");
        }
    }
}
