using FinanzasWeb.Models;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize]
    public class CategoriasController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public CategoriasController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index(string? tipo = null)
        {
            var categorias = await _finanzasService.GetCategoriasAsync();
            if (!string.IsNullOrWhiteSpace(tipo) && tipo != "Todos")
            {
                categorias = categorias.Where(c => c.Tipo == tipo).ToList();
            }

            ViewBag.TipoSeleccionado = tipo ?? "Todos";
            return View(categorias);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Categoria model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.CrearCategoriaAsync(model);
                    TempData["SuccessMessage"] = $"Categoría '{model.Nombre}' creada exitosamente.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Por favor verifica los datos ingresados para la categoría.";
            }

            return RedirectToAction(nameof(Index), new { tipo = model.Tipo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Categoria model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _finanzasService.ActualizarCategoriaAsync(model);
                    TempData["SuccessMessage"] = $"Categoría '{model.Nombre}' actualizada con éxito.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Los datos ingresados para editar la categoría no son válidos.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _finanzasService.EliminarCategoriaAsync(id);
                TempData["SuccessMessage"] = "Categoría eliminada con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
