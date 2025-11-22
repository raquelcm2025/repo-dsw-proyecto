using WebApplication12.Data;
using WebApplication12.Models;

using Microsoft.AspNetCore.Mvc;

namespace WebApplication12.Controllers
{
    public class ProyectoController : Controller
    {
        private readonly IProyectoDAO _dao;

        public ProyectoController(IProyectoDAO dao)
        { _dao = dao; }
        public IActionResult Index()
        {
            var lista = _dao.Listar();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Proyecto());
        }

        [HttpPost]
        public IActionResult Create(Proyecto p)
        {
            if (!ModelState.IsValid) {
                   return View(p);
            }
            _dao.Insertar(p);
            //guardar  mesnaje en tempdata

            TempData["Mensaje"] = $"¡Proyecto '{p.CodigoInterno}' agregado con éxito";
            //peticion index
            return RedirectToAction("Index");
        }

    }
}
