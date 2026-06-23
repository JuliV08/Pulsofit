using Microsoft.AspNetCore.Mvc;
using Pulsofit.DAL;
using Pulsofit.Models;

namespace Pulsofit.Controllers
{
    public class RolController : Controller
    {
        private readonly RolDAL _rolDAL;

        public RolController(RolDAL rolDAL)
        {
            _rolDAL = rolDAL;
        }

        private bool EstaLogueado() =>
            HttpContext.Session.GetString("UsuarioLogueado") != null;

        public IActionResult Index()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            return View(_rolDAL.ListarRoles());
        }

        public IActionResult Crear()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            return View(new Rol());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Rol rol)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");

            if (!ModelState.IsValid) return View(rol);

            if (_rolDAL.ExisteRol(rol.Nombre))
            {
                ModelState.AddModelError("Nombre", "Ya existe un rol con ese nombre");
                return View(rol);
            }

            try
            {
                _rolDAL.InsertarRol(rol);
                TempData["Exito"] = $"Rol '{rol.Nombre}' creado correctamente";
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Error al guardar el rol");
                return View(rol);
            }
        }

        public IActionResult Editar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            var rol = _rolDAL.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Rol rol)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");

            if (!ModelState.IsValid) return View(rol);

            if (_rolDAL.ExisteRol(rol.Nombre, rol.Id))
            {
                ModelState.AddModelError("Nombre", "Ya existe un rol con ese nombre");
                return View(rol);
            }

            try
            {
                _rolDAL.ActualizarRol(rol);
                TempData["Exito"] = "Rol actualizado correctamente";
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Error al actualizar el rol");
                return View(rol);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");

            try
            {
                _rolDAL.EliminarRol(id);
                TempData["Exito"] = "Rol eliminado correctamente";
            }
            catch
            {
                TempData["Error"] = "No se puede eliminar el rol porque tiene usuarios asignados";
            }
            return RedirectToAction("Index");
        }
    }
}
