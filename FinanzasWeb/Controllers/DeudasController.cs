using FinanzasWeb.Models.ViewModels;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class DeudasController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public DeudasController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var deudas = await _finanzasService.GetDeudasAsync();
            ViewBag.Cuentas = await _finanzasService.GetCuentasAsync();
            return View(deudas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Abonar(AbonoDeudaVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.RealizarAbonoDeudaAsync(model);
                    TempData["SuccessMessage"] = "Abono a deuda registrado. El abono a capital redujo la deuda real.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
