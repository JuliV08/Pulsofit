using Microsoft.AspNetCore.Mvc;
using Pulsofit.DAL;

namespace Pulsofit.Controllers
{
    public class HomeController : Controller
    {
        private readonly UsuarioDAL _usuarioDAL;
        private readonly RolDAL _rolDAL;
        private readonly VehiculoDAL _vehiculoDAL;

        public HomeController(UsuarioDAL usuarioDAL, RolDAL rolDAL, VehiculoDAL vehiculoDAL)
        {
            _usuarioDAL = usuarioDAL;
            _rolDAL = rolDAL;
            _vehiculoDAL = vehiculoDAL;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UsuarioLogueado") == null)
                return RedirectToAction("Index", "Usuario");

            ViewBag.UsuarioLogueado = HttpContext.Session.GetString("UsuarioLogueado");
            ViewBag.TotalUsuarios = _usuarioDAL.ListarUsuarios().Count;
            ViewBag.TotalRoles = _rolDAL.ListarRoles().Count;
            ViewBag.TotalVehiculos = _vehiculoDAL.ContarVehiculos();
            return View();
        }
    }
}
