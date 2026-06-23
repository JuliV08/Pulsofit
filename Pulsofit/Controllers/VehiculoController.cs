using Microsoft.AspNetCore.Mvc;
using Pulsofit.DAL;
using Pulsofit.Models;

namespace Pulsofit.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly VehiculoDAL _vehiculoDAL;

        public VehiculoController(VehiculoDAL vehiculoDAL)
        {
            _vehiculoDAL = vehiculoDAL;
        }

        private bool EstaLogueado() =>
            HttpContext.Session.GetString("UsuarioLogueado") != null;

        public IActionResult Index(string? filtro)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            ViewBag.Filtro = filtro;
            return View(_vehiculoDAL.ListarVehiculos(filtro));
        }

        public IActionResult Detalle(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            var v = _vehiculoDAL.ObtenerPorId(id);
            if (v == null) return NotFound();
            return View(v);
        }

        public IActionResult Crear()
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            return View(new Vehiculo { Anio = DateTime.Now.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");

            if (!ModelState.IsValid) return View(vehiculo);

            if (_vehiculoDAL.ExistePatente(vehiculo.Patente))
            {
                ModelState.AddModelError("Patente", "Ya existe un vehículo con esa patente");
                return View(vehiculo);
            }

            try
            {
                _vehiculoDAL.InsertarVehiculo(vehiculo);
                TempData["Exito"] = $"Vehículo '{vehiculo.Patente}' registrado correctamente";
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Error al guardar el vehículo");
                return View(vehiculo);
            }
        }

        public IActionResult Editar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            var v = _vehiculoDAL.ObtenerPorId(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Vehiculo vehiculo)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");

            if (!ModelState.IsValid) return View(vehiculo);

            if (_vehiculoDAL.ExistePatente(vehiculo.Patente, vehiculo.Id))
            {
                ModelState.AddModelError("Patente", "Ya existe un vehículo con esa patente");
                return View(vehiculo);
            }

            try
            {
                _vehiculoDAL.ActualizarVehiculo(vehiculo);
                TempData["Exito"] = "Vehículo actualizado correctamente";
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Error al actualizar el vehículo");
                return View(vehiculo);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            if (!EstaLogueado()) return RedirectToAction("Index", "Usuario");
            _vehiculoDAL.EliminarVehiculo(id);
            TempData["Exito"] = "Vehículo eliminado correctamente";
            return RedirectToAction("Index");
        }
    }
}
