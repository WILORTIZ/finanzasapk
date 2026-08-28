using FinanzasWeb.Models;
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

        public async Task<IActionResult> Index(string estado = "Activas")
        {
            bool soloActivas = (estado != "Pagadas" && estado != "Todas");
            var deudas = await _finanzasService.GetDeudasAsync(soloActivas: false);

            if (estado == "Pagadas")
            {
                deudas = deudas.Where(d => d.SaldoPendiente <= 0 || !d.Activa).ToList();
            }
            else if (estado == "Activas" || string.IsNullOrEmpty(estado))
            {
                deudas = deudas.Where(d => d.SaldoPendiente > 0 && d.Activa).ToList();
            }

            ViewBag.EstadoSeleccionado = estado;
            ViewBag.Cuentas = await _finanzasService.GetCuentasAsync();
            return View(deudas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Deuda model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.CrearDeudaAsync(model);
                    TempData["SuccessMessage"] = $"Compromiso / Deuda '{model.Acreedor}' registrada con éxito.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Por favor verifica los datos ingresados para la deuda.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Deuda model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.ActualizarDeudaAsync(model);
                    TempData["SuccessMessage"] = $"Deuda '{model.Acreedor}' actualizada con éxito.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Los datos ingresados para editar la deuda no son válidos.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _finanzasService.EliminarDeudaAsync(id);
                TempData["SuccessMessage"] = "Deuda removida de la sección de pasivos. Todo el historial de pagos y movimientos contables se mantiene 100% preservado en el Libro Diario.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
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
                    TempData["SuccessMessage"] = "Abono a deuda registrado. El abono a capital redujo la deuda real y se auditó en el Libro Diario.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Por favor revisa los datos del abono.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
