using FinanzasWeb.Models;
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
        public async Task<IActionResult> Crear(Cuenta model, decimal saldoInicial = 0, string? observacionSaldoInicial = null)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.CrearCuentaAsync(model, saldoInicial, observacionSaldoInicial);
                    TempData["SuccessMessage"] = $"Cuenta '{model.Nombre}' creada exitosamente con saldo inicial de ${saldoInicial:N2} COP.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Por favor verifica los datos ingresados para la cuenta.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Cuenta model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.ActualizarCuentaAsync(model);
                    TempData["SuccessMessage"] = $"Cuenta '{model.Nombre}' actualizada con éxito.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Los datos ingresados para actualizar la cuenta no son válidos.";
            }

            return RedirectToAction(nameof(Index));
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
                    TempData["SuccessMessage"] = "Transferencia interna realizada con éxito (Movimiento neutro que no altera el patrimonio).";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Por favor revisa los datos de la transferencia.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            try
            {
                await _finanzasService.CambiarEstadoCuentaAsync(id);
                TempData["SuccessMessage"] = "Estado de la cuenta modificado con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _finanzasService.EliminarCuentaAsync(id);
                TempData["SuccessMessage"] = "Cuenta eliminada con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
