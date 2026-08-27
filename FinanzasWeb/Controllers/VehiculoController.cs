using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class VehiculoController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public VehiculoController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var mantenimientos = await _finanzasService.GetMantenimientosMotoAsync();
            ViewBag.TCOTotal = mantenimientos.Sum(m => m.Costo);
            return View(mantenimientos);
        }
    }
}
