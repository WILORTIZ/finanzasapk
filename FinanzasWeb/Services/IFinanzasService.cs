using FinanzasWeb.Models;
using FinanzasWeb.Models.ViewModels;

namespace FinanzasWeb.Services
{
    public interface IFinanzasService
    {
        Task<DashboardVM> GetDashboardVMAsync();
        Task<List<Movimiento>> GetMovimientosAsync(string? busqueda = null, string? tipo = null);
        Task<Movimiento> RegistrarMovimientoAsync(MovimientoCreateVM model);
        Task RealizarTransferenciaAsync(TransferenciaVM model);
        Task RealizarAbonoDeudaAsync(AbonoDeudaVM model);
        Task<CierreContable> GenerarCierreQuincenalAsync(string dictamen);
        Task<string> GenerarProximoFolioAsync();
        Task<List<Cuenta>> GetCuentasAsync();
        Task<List<Deuda>> GetDeudasAsync(bool soloActivas = true);
        Task<Deuda?> GetDeudaByIdAsync(int id);
        Task<Deuda> CrearDeudaAsync(Deuda model);
        Task<Deuda> ActualizarDeudaAsync(Deuda model);
        Task EliminarDeudaAsync(int id);
        Task<List<CuentaPorCobrar>> GetCarteraAsync();
        Task<List<Categoria>> GetCategoriasAsync();
        Task<Categoria?> GetCategoriaByIdAsync(int id);
        Task<Categoria> CrearCategoriaAsync(Categoria categoria);
        Task<Categoria> ActualizarCategoriaAsync(Categoria categoria);
        Task EliminarCategoriaAsync(int id);

        Task<Cuenta?> GetCuentaByIdAsync(int id);
        Task<Cuenta> CrearCuentaAsync(Cuenta cuenta, decimal saldoInicial, string? observacionSaldoInicial = null);
        Task<Cuenta> ActualizarCuentaAsync(Cuenta cuenta);
        Task CambiarEstadoCuentaAsync(int id);
        Task EliminarCuentaAsync(int id);
        Task<List<MantenimientoVehiculo>> GetMantenimientosMotoAsync();
        Task RegistrarMantenimientoMotoAsync(string concepto, decimal costo, string trazabilidad);
        Task<List<GastoFijo>> GetGastosFijosAsync();
        Task<GastoFijo?> GetGastoFijoByIdAsync(int id);
        Task<GastoFijo> CrearGastoFijoAsync(GastoFijo model);
        Task<GastoFijo> ActualizarGastoFijoAsync(GastoFijo model);
        Task EliminarGastoFijoAsync(int id);
        Task CambiarEstadoGastoFijoAsync(int id);
        Task<Movimiento> PagarGastoFijoAsync(int gastoFijoId, int cuentaId, decimal valor, DateTime fecha, string? observacion);
        Task<(decimal TotalMensual, decimal TotalQuincenal, int CantidadActivos, int ProximosVencer)> GetResumenGastosFijosAsync();
        Task AnularMovimientoAsync(int movimientoId, string motivo, string usuarioActual);
        Task<List<Usuario>> GetUsuariosAsync();
        Task<Usuario?> GetUsuarioByIdAsync(int id);
        Task<Usuario> CrearUsuarioAsync(Usuario usuario, string password);
        Task ActualizarUsuarioAsync(Usuario usuario);
        Task CambiarPasswordUsuarioAsync(int usuarioId, string nuevoPassword);
        Task CambiarEstadoUsuarioAsync(int usuarioId);
        Task<CuentaPorCobrar?> GetCuentaPorCobrarByIdAsync(int id);
        Task<Movimiento> PrestarDineroAsync(int? cuentaPorCobrarId, string? nuevoDeudor, decimal monto, int cuentaOrigenId, string concepto, string? observacion, string? telefono = null, int? totalCuotas = null, DateTime? fechaVencimiento = null, string? frecuenciaPago = "Mensual");
        Task<Movimiento> RegistrarAbonoCarteraAsync(int cuentaPorCobrarId, decimal monto, int cuentaDestinoId, string concepto, string? observacion, int? cuotasAbonadas = 1, DateTime? proximaFechaVencimiento = null);
        Task<CuentaPorCobrar> EditarCuentaPorCobrarAsync(int id, string deudor, string concepto, string? observacion, string? telefono, int? totalCuotas = null, int? cuotasPagadas = null, DateTime? fechaVencimiento = null, string? frecuenciaPago = "Mensual");
        Task<List<Movimiento>> GetHistorialDeudorAsync(int cuentaPorCobrarId);
    }
}
