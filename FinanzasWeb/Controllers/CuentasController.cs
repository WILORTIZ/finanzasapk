using FinanzasWeb.Models.ViewModels;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class CuentasController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public CuentasController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var cuentas = await _finanzasService.GetCuentasAsync();
            return View(cuentas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Transferir(TransferenciaVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.RealizarTransferenciaAsync(model);
                    TempData["SuccessMessage"] = "Transferencia interna realizada con éxito (Movimiento neutro).";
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
