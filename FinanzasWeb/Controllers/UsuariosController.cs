using FinanzasWeb.Models;
using FinanzasWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly IFinanzasService _finanzasService;

        public UsuariosController(IFinanzasService finanzasService)
        {
            _finanzasService = finanzasService;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _finanzasService.GetUsuariosAsync();
            return View(usuarios);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(string nombreUsuario, string nombreCompleto, string rol, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
                {
                    TempData["ErrorMessage"] = "El nombre de usuario y la contraseña son obligatorios.";
                    return RedirectToAction(nameof(Index));
                }

                var nuevoUsuario = new Usuario
                {
                    NombreUsuario = nombreUsuario.Trim().ToLower(),
                    NombreCompleto = string.IsNullOrWhiteSpace(nombreCompleto) ? nombreUsuario : nombreCompleto.Trim(),
                    Rol = string.IsNullOrWhiteSpace(rol) ? "Cajero" : rol
                };

                await _finanzasService.CrearUsuarioAsync(nuevoUsuario, password);
                TempData["SuccessMessage"] = $"Usuario '{nuevoUsuario.NombreUsuario}' ({nuevoUsuario.Rol}) creado exitosamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, string nombreCompleto, string rol, bool activo)
        {
            try
            {
                var usuario = await _finanzasService.GetUsuarioByIdAsync(id);
                if (usuario == null)
                {
                    TempData["ErrorMessage"] = "Usuario no encontrado.";
                    return RedirectToAction(nameof(Index));
                }

                // Prevenir auto-desactivación del admin principal
                if (usuario.NombreUsuario.ToLower() == "andres" && !activo)
                {
                    TempData["ErrorMessage"] = "No se puede desactivar la cuenta principal del Administrador.";
                    return RedirectToAction(nameof(Index));
                }

                usuario.NombreCompleto = nombreCompleto.Trim();
                usuario.Rol = rol;
                usuario.Activo = activo;

                await _finanzasService.ActualizarUsuarioAsync(usuario);
                TempData["SuccessMessage"] = $"Datos del usuario '{usuario.NombreUsuario}' actualizados correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(int usuarioId, string nuevoPassword)
        {
            try
            {
                await _finanzasService.CambiarPasswordUsuarioAsync(usuarioId, nuevoPassword);
                TempData["SuccessMessage"] = "Contraseña actualizada exitosamente. El usuario podrá iniciar sesión con su nueva clave.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            try
            {
                var usuario = await _finanzasService.GetUsuarioByIdAsync(id);
                if (usuario != null && usuario.NombreUsuario.ToLower() == "andres")
                {
                    TempData["ErrorMessage"] = "No se puede desactivar la cuenta principal del Administrador.";
                    return RedirectToAction(nameof(Index));
                }

                await _finanzasService.CambiarEstadoUsuarioAsync(id);
                TempData["SuccessMessage"] = "Estado del usuario actualizado.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
