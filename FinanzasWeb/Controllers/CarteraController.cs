using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class CarteraController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public CarteraController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var cartera = await _finanzasService.GetCarteraAsync();
            ViewBag.Cuentas = await _finanzasService.GetCuentasAsync();
            return View(cartera);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Prestar(int? cuentaPorCobrarId, string? nuevoDeudor, decimal monto, int cuentaOrigenId, string concepto, string? observacion, string? telefono, int? totalCuotas, DateTime? fechaVencimiento, string? frecuenciaPago)
        {
            try
            {
                var mov = await _finanzasService.PrestarDineroAsync(cuentaPorCobrarId, nuevoDeudor, monto, cuentaOrigenId, concepto, observacion, telefono, totalCuotas, fechaVencimiento, frecuenciaPago);
                TempData["SuccessMessage"] = $"Préstamo por ${monto:N2} COP registrado con éxito bajo el folio {mov.Folio}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Abonar(int cuentaPorCobrarId, decimal monto, int cuentaDestinoId, string concepto, string? observacion, int? cuotasAbonadas, DateTime? proximaFechaVencimiento)
        {
            try
            {
                var mov = await _finanzasService.RegistrarAbonoCarteraAsync(cuentaPorCobrarId, monto, cuentaDestinoId, concepto, observacion, cuotasAbonadas, proximaFechaVencimiento);
                TempData["SuccessMessage"] = $"Abono por ${monto:N2} COP registrado con éxito bajo el folio {mov.Folio}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, string deudor, string concepto, string? observacion, string? telefono, int? totalCuotas, int? cuotasPagadas, DateTime? fechaVencimiento, string? frecuenciaPago)
        {
            try
            {
                await _finanzasService.EditarCuentaPorCobrarAsync(id, deudor, concepto, observacion, telefono, totalCuotas, cuotasPagadas, fechaVencimiento, frecuenciaPago);
                TempData["SuccessMessage"] = "Datos del deudor y plan de cuotas actualizados correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Historial(int id)
        {
            try
            {
                var cartera = await _finanzasService.GetCuentaPorCobrarByIdAsync(id);
                if (cartera == null) return NotFound();

                var movimientos = await _finanzasService.GetHistorialDeudorAsync(id);
                decimal valorCuotaEstimada = 0;
                if (cartera.TotalCuotas.HasValue && cartera.TotalCuotas.Value > 0)
                {
                    valorCuotaEstimada = cartera.MontoTotalPrestado / cartera.TotalCuotas.Value;
                }

                var resultado = new
                {
                    deudor = cartera.Deudor,
                    concepto = cartera.Concepto,
                    totalPrestado = cartera.MontoTotalPrestado,
                    totalAbonado = cartera.MontoTotalAbonado,
                    saldoPendiente = cartera.SaldoPendiente,
                    estado = cartera.Estado,
                    totalCuotas = cartera.TotalCuotas,
                    cuotasPagadas = cartera.CuotasPagadas ?? 0,
                    cuotasPendientes = cartera.TotalCuotas.HasValue ? Math.Max(0, cartera.TotalCuotas.Value - (cartera.CuotasPagadas ?? 0)) : (int?)null,
                    fechaVencimiento = cartera.FechaVencimiento?.ToString("dd/MM/yyyy"),
                    frecuenciaPago = cartera.FrecuenciaPago ?? "Mensual",
                    valorCuotaEstimada = valorCuotaEstimada,
                    telefono = cartera.TelefonoContacto,
                    observacion = cartera.Observacion,
                    movimientos = movimientos.Select(m => new
                    {
                        folio = m.Folio,
                        fecha = m.Fecha.ToString("dd/MM/yyyy HH:mm"),
                        tipo = m.TipoMovimiento,
                        concepto = m.Concepto,
                        observacion = m.Observacion,
                        valor = m.Valor,
                        anulado = m.Anulado,
                        motivoAnulacion = m.MotivoAnulacion,
                        cuenta = m.TipoMovimiento == "PrestamoOtorgado" 
                            ? (m.CuentaOrigen != null ? m.CuentaOrigen.Nombre : "N/A") 
                            : (m.CuentaDestino != null ? m.CuentaDestino.Nombre : "N/A")
                    })
                };
                return Json(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
