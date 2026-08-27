using FinanzasWeb.Models.ViewModels;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class MovimientosController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public MovimientosController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index(string? busqueda, string? tipo)
        {
            var movimientos = await _finanzasService.GetMovimientosAsync(busqueda, tipo);
            ViewBag.Busqueda = busqueda;
            ViewBag.Tipo = tipo;
            return View(movimientos);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Cuentas = await _finanzasService.GetCuentasAsync();
            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Deudas = await _finanzasService.GetDeudasAsync();
            ViewBag.Cartera = await _finanzasService.GetCarteraAsync();
            ViewBag.ProximoFolio = await _finanzasService.GenerarProximoFolioAsync();

            return View(new MovimientoCreateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(MovimientoCreateVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.RegistrarMovimientoAsync(model);
                    TempData["SuccessMessage"] = "Movimiento registrado con éxito y auditado al centavo.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    TempData["ErrorMessage"] = ex.Message;
                }
            }

            ViewBag.Cuentas = await _finanzasService.GetCuentasAsync();
            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Deudas = await _finanzasService.GetDeudasAsync();
            ViewBag.Cartera = await _finanzasService.GetCarteraAsync();
            ViewBag.ProximoFolio = await _finanzasService.GenerarProximoFolioAsync();

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id, string motivo)
        {
            try
            {
                var usuarioActual = User.Identity?.Name ?? "Administrador";
                await _finanzasService.AnularMovimientoAsync(id, motivo, usuarioActual);
                TempData["SuccessMessage"] = "Movimiento anulado exitosamente. Los saldos de las cuentas involucradas fueron revertidos de forma automática.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
