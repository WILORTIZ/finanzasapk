using FinanzasWeb.Data;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class AuditoriaController : Controller
    {
        private readonly IFinanzasService _finanzasService;
        private readonly FinanzasDbContext _context;

        public AuditoriaController(IFinanzasService finanzasService, FinanzasDbContext context)
        {
            _finanzasService = finanzasService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cierres = await _context.CierresContables
                .OrderByDescending(c => c.FechaCierre)
                .ToListAsync();
            return View(cierres);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarCierre(string dictamen)
        {
            if (string.IsNullOrWhiteSpace(dictamen))
            {
                dictamen = "Cierre de quincena generado sin observaciones. Trazabilidad validada al centavo.";
            }

            var cierre = await _finanzasService.GenerarCierreQuincenalAsync(dictamen);
            TempData["SuccessMessage"] = $"Cierre contable {cierre.FolioCierre} generado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
