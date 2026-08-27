using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public DashboardController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _finanzasService.GetDashboardVMAsync();
            return View(model);
        }
    }
}
