using FinanzasWeb.Models;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class GastosFijosController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public GastosFijosController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var gastos = await _finanzasService.GetGastosFijosAsync();
            var resumen = await _finanzasService.GetResumenGastosFijosAsync();
            var cuentas = await _finanzasService.GetCuentasAsync();

            ViewBag.TotalMensual = resumen.TotalMensual;
            ViewBag.TotalQuincenal = resumen.TotalQuincenal;
            ViewBag.CantidadActivos = resumen.CantidadActivos;
            ViewBag.ProximosVencer = resumen.ProximosVencer;
            ViewBag.Cuentas = cuentas.Where(c => c.Activa).ToList();

            return View(gastos);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Cuentas = (await _finanzasService.GetCuentasAsync()).Where(c => c.Activa).ToList();
            return View(new GastoFijo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(GastoFijo model)
        {
            if (ModelState.IsValid)
            {
                await _finanzasService.CrearGastoFijoAsync(model);
                TempData["SuccessMessage"] = $"Gasto fijo '{model.Nombre}' programado exitosamente con periodicidad {model.Frecuencia}.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Cuentas = (await _finanzasService.GetCuentasAsync()).Where(c => c.Activa).ToList();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var gasto = await _finanzasService.GetGastoFijoByIdAsync(id);
            if (gasto == null)
            {
                TempData["ErrorMessage"] = "El gasto fijo solicitado no existe.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Cuentas = (await _finanzasService.GetCuentasAsync()).Where(c => c.Activa).ToList();
            return View(gasto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(GastoFijo model)
        {
            if (ModelState.IsValid)
            {
                await _finanzasService.ActualizarGastoFijoAsync(model);
                TempData["SuccessMessage"] = $"Gasto fijo '{model.Nombre}' actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categorias = await _finanzasService.GetCategoriasAsync();
            ViewBag.Cuentas = (await _finanzasService.GetCuentasAsync()).Where(c => c.Activa).ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            await _finanzasService.CambiarEstadoGastoFijoAsync(id);
            TempData["SuccessMessage"] = "Estado del gasto fijo modificado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _finanzasService.EliminarGastoFijoAsync(id);
            TempData["SuccessMessage"] = "Gasto fijo eliminado del cronograma correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pagar(int gastoFijoId, int cuentaId, decimal valor, DateTime fecha, string? observacion)
        {
            try
            {
                var mov = await _finanzasService.PagarGastoFijoAsync(gastoFijoId, cuentaId, valor, fecha, observacion);
                TempData["SuccessMessage"] = $"¡Pago ejecutado con éxito! Se generó el movimiento contable #{mov.Folio} por valor de ${valor:N2} COP.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
