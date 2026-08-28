using FinanzasWeb.Data;
using FinanzasWeb.Models;
using FinanzasWeb.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinanzasWeb.Services
{
    public class FinanzasService : IFinanzasService
    {
        private readonly FinanzasDbContext _context;

        public FinanzasService(FinanzasDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardVM> GetDashboardVMAsync()
        {
            var cuentas = await _context.Cuentas.Where(c => c.Activa).ToListAsync();
            var deudas = await _context.Deudas.Where(d => d.Activa).ToListAsync();
            var cartera = await _context.CuentasPorCobrar.Where(c => c.Estado == "Activa").ToListAsync();
            var ultimosMovimientos = await _context.Movimientos
                .Include(m => m.Categoria)
                .Include(m => m.CuentaOrigen)
                .Include(m => m.CuentaDestino)
                .Include(m => m.Deuda)
                .OrderByDescending(m => m.Fecha)
                .Take(15)
                .ToListAsync();

            var mantenimientosMoto = await _context.MantenimientosVehiculo.SumAsync(m => (decimal?)m.Costo) ?? 0m;

            var liquidezDisponible = cuentas.Sum(c => c.SaldoActual);
            var carteraTotal = cartera.Sum(c => c.SaldoPendiente);
            var cuantasDineroTengo = liquidezDisponible + carteraTotal;

            var deudaTradicional = deudas.Where(d => d.TipoDeuda == "PrestamoTradicional").Sum(d => d.SaldoPendiente);
            var deudaTarjetas = deudas.Where(d => d.TipoDeuda == "TarjetaCredito").Sum(d => d.SaldoPendiente);
            var deudaTerceros = deudas.Where(d => d.TipoDeuda == "TerceroInformal" || d.TipoDeuda == "Familiar").Sum(d => d.SaldoPendiente);
            var cuantoDeboTotal = deudas.Sum(d => d.SaldoPendiente);

            var gastosEjecutados = await _context.Movimientos
                .Where(m => !m.Anulado && m.TipoMovimiento == "Gasto" && m.Fecha.Month == DateTime.Now.Month)
                .SumAsync(m => (decimal?)m.Valor) ?? 0m;

            var ingresosEjecutados = await _context.Movimientos
                .Where(m => !m.Anulado && m.TipoMovimiento == "Ingreso" && m.Fecha.Month == DateTime.Now.Month)
                .SumAsync(m => (decimal?)m.Valor) ?? 0m;

            var patrimonioNeto = cuantasDineroTengo - cuantoDeboTotal;

            // Alertas
            var tarjetaNu = deudas.FirstOrDefault(d => d.TipoDeuda == "TarjetaCredito");
            double porcentajeTarjetaNu = 0;
            if (tarjetaNu != null && tarjetaNu.CupoTotal.HasValue && tarjetaNu.CupoTotal > 0)
            {
                porcentajeTarjetaNu = (double)(tarjetaNu.SaldoPendiente / tarjetaNu.CupoTotal.Value) * 100;
            }

            var vm = new DashboardVM
            {
                CuantoDineroTengo = cuantasDineroTengo,
                LiquidezDisponibleHoy = liquidezDisponible,
                CarteraExigible = carteraTotal,
                CuantoDebo = cuantoDeboTotal,
                DeudaTradicional = deudaTradicional,
                DeudaTarjetaCredito = deudaTarjetas,
                DeudaTerceros = deudaTerceros,
                GastosComprometidos = gastosEjecutados,
                GastosEjecutadosPeriodo = gastosEjecutados,
                IngresosTotalesPeriodo = ingresosEjecutados,
                PatrimonioNeto = patrimonioNeto,
                SaldoFondoEmergencia = liquidezDisponible > 2500000m ? 2500000m : liquidezDisponible,
                PorcentajeCargaFinanciera = ingresosEjecutados > 0 ? (double)(gastosEjecutados / ingresosEjecutados) * 100 : 0,
                PorcentajeUsoTarjetaNu = porcentajeTarjetaNu,
                Cuentas = cuentas,
                Deudas = deudas,
                CuentasPorCobrar = cartera,
                UltimosMovimientos = ultimosMovimientos
            };

            return vm;
        }

        public async Task<List<Movimiento>> GetMovimientosAsync(string? busqueda = null, string? tipo = null)
        {
            var query = _context.Movimientos
                .Include(m => m.Categoria)
                .Include(m => m.CuentaOrigen)
                .Include(m => m.CuentaDestino)
                .Include(m => m.Deuda)
                .Include(m => m.CuentaPorCobrar)
                .AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(m => m.Concepto.Contains(busqueda) || m.Folio.Contains(busqueda) || (m.Observacion != null && m.Observacion.Contains(busqueda)));
            }

            if (!string.IsNullOrEmpty(tipo))
            {
                query = query.Where(m => m.TipoMovimiento == tipo);
            }

            return await query.OrderByDescending(m => m.Fecha).ToListAsync();
        }

        public async Task<string> GenerarProximoFolioAsync()
        {
            var anio = DateTime.Now.Year;
            var mes = DateTime.Now.Month.ToString("D2");
            var prefijo = $"RF-{anio}-{mes}-";

            var ultimosFolios = await _context.Movimientos
                .Where(m => m.Folio.StartsWith(prefijo))
                .Select(m => m.Folio)
                .ToListAsync();

            int maxSecuencia = 0;
            foreach (var f in ultimosFolios)
            {
                var partes = f.Split('-');
                if (partes.Length >= 4 && int.TryParse(partes[3], out int sec))
                {
                    if (sec > maxSecuencia) maxSecuencia = sec;
                }
            }

            return $"{prefijo}{(maxSecuencia + 1):D3}";
        }

        public async Task<Movimiento> RegistrarMovimientoAsync(MovimientoCreateVM model)
        {
            var folio = await GenerarProximoFolioAsync();

            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = model.Fecha,
                Concepto = model.Concepto,
                Valor = model.Valor,
                TipoMovimiento = model.TipoMovimiento,
                CategoriaId = model.CategoriaId,
                CuentaOrigenId = model.CuentaOrigenId,
                CuentaDestinoId = model.CuentaDestinoId,
                DeudaId = model.DeudaId,
                CuentaPorCobrarId = model.CuentaPorCobrarId,
                ComponenteCapital = model.ComponenteCapital,
                ComponenteInteres = model.ComponenteInteres,
                Observacion = model.Observacion
            };

            // Ajuste y validación estricta de saldos en cuentas
            if (model.TipoMovimiento == "Gasto")
            {
                if (model.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(model.CuentaOrigenId.Value);
                    if (cOrigen == null)
                    {
                        throw new InvalidOperationException("La cuenta de origen seleccionada no existe.");
                    }
                    if (cOrigen.SaldoActual < model.Valor)
                    {
                        throw new InvalidOperationException($"Fondos insuficientes: No tienes suficiente dinero en la cuenta '{cOrigen.Nombre}' (Saldo disponible: ${cOrigen.SaldoActual:N2} COP). No se permite registrar un gasto de ${model.Valor:N2} COP que deje la cuenta en saldo negativo.");
                    }
                    cOrigen.SaldoActual -= model.Valor;
                }
            }
            else if (model.TipoMovimiento == "Ingreso" || model.TipoMovimiento == "Rendimiento")
            {
                if (model.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(model.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual += model.Valor;
                }
            }
            else if (model.TipoMovimiento == "PrestamoOtorgado")
            {
                // Sale dinero de la cuenta y aumenta la cartera a favor
                if (model.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(model.CuentaOrigenId.Value);
                    if (cOrigen == null)
                    {
                        throw new InvalidOperationException("La cuenta de origen seleccionada no existe.");
                    }
                    if (cOrigen.SaldoActual < model.Valor)
                    {
                        throw new InvalidOperationException($"Fondos insuficientes: La cuenta '{cOrigen.Nombre}' solo dispone de ${cOrigen.SaldoActual:N2} COP y estás intentando prestar ${model.Valor:N2} COP.");
                    }
                    cOrigen.SaldoActual -= model.Valor;
                }
                if (model.CuentaPorCobrarId.HasValue)
                {
                    var cartera = await _context.CuentasPorCobrar.FindAsync(model.CuentaPorCobrarId.Value);
                    if (cartera != null)
                    {
                        cartera.MontoTotalPrestado += model.Valor;
                        cartera.SaldoPendiente += model.Valor;
                        cartera.Estado = "Activa";
                        cartera.FechaUltimoMovimiento = model.Fecha;
                    }
                }
            }
            else if (model.TipoMovimiento == "PrestamoRecibido")
            {
                // Entra dinero a la cuenta y aumenta la deuda
                if (model.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(model.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual += model.Valor;
                }
                if (model.DeudaId.HasValue)
                {
                    var deuda = await _context.Deudas.FindAsync(model.DeudaId.Value);
                    if (deuda != null) deuda.SaldoPendiente += model.Valor;
                }
            }
            else if (model.TipoMovimiento == "CobroCartera")
            {
                // Recibimos cobro/abono: Aumenta liquidez y disminuye cartera a favor
                if (model.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(model.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual += model.Valor;
                }
                if (model.CuentaPorCobrarId.HasValue)
                {
                    var cartera = await _context.CuentasPorCobrar.FindAsync(model.CuentaPorCobrarId.Value);
                    if (cartera != null)
                    {
                        cartera.MontoTotalAbonado += model.Valor;
                        cartera.SaldoPendiente -= model.Valor;
                        if (cartera.SaldoPendiente <= 0)
                        {
                            cartera.SaldoPendiente = 0;
                            cartera.Estado = "Pagada";
                        }
                        cartera.FechaUltimoMovimiento = model.Fecha;
                    }
                }
            }
            else if (model.TipoMovimiento == "AbonoDeuda" || model.TipoMovimiento == "PagoDeuda")
            {
                // Sale dinero de la cuenta de origen y se descuenta el saldo pendiente de la deuda
                if (model.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(model.CuentaOrigenId.Value);
                    if (cOrigen == null)
                    {
                        throw new InvalidOperationException("La cuenta de origen seleccionada no existe.");
                    }
                    if (cOrigen.SaldoActual < model.Valor)
                    {
                        throw new InvalidOperationException($"Fondos insuficientes: No tienes suficiente dinero en la cuenta '{cOrigen.Nombre}' (Saldo disponible: ${cOrigen.SaldoActual:N2} COP). No se permite realizar un pago de deuda de ${model.Valor:N2} COP que deje la cuenta en saldo negativo.");
                    }
                    cOrigen.SaldoActual -= model.Valor;
                }
                if (model.DeudaId.HasValue)
                {
                    var deuda = await _context.Deudas.FindAsync(model.DeudaId.Value);
                    if (deuda != null)
                    {
                        var capital = model.ComponenteCapital ?? model.Valor;
                        deuda.SaldoPendiente -= capital;
                        if (deuda.SaldoPendiente <= 0)
                        {
                            deuda.SaldoPendiente = 0;
                            deuda.Activa = false;
                        }
                        deuda.CuotasPagadas += 1;
                    }
                }
                if (!model.CategoriaId.HasValue)
                {
                    var catCapital = await _context.Categorias.FirstOrDefaultAsync(c => c.Nombre.Contains("Deudas (Capital)"));
                    if (catCapital != null) movimiento.CategoriaId = catCapital.Id;
                }
            }

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();

            // Si es mantenimiento de moto, registrar en la hoja de vida
            if (model.CategoriaId.HasValue)
            {
                var cat = await _context.Categorias.FindAsync(model.CategoriaId.Value);
                if (cat != null && cat.Nombre.Contains("Moto"))
                {
                    await RegistrarMantenimientoMotoAsync(model.Concepto, model.Valor, folio);
                }
            }

            return movimiento;
        }

        public async Task RealizarTransferenciaAsync(TransferenciaVM model)
        {
            if (model.CuentaOrigenId == model.CuentaDestinoId)
                throw new InvalidOperationException("Las cuentas de origen y destino no pueden ser iguales.");

            var cOrigen = await _context.Cuentas.FindAsync(model.CuentaOrigenId);
            var cDestino = await _context.Cuentas.FindAsync(model.CuentaDestinoId);

            if (cOrigen == null || cDestino == null)
                throw new InvalidOperationException("Cuenta de origen o destino no encontrada.");

            if (cOrigen.SaldoActual < model.Valor)
                throw new InvalidOperationException($"Fondos insuficientes: La cuenta '{cOrigen.Nombre}' solo dispone de ${cOrigen.SaldoActual:N2} COP y estás intentando transferir ${model.Valor:N2} COP.");

            cOrigen.SaldoActual -= model.Valor;
            cDestino.SaldoActual += model.Valor;

            var folio = await GenerarProximoFolioAsync();
            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = DateTime.Now,
                Concepto = $"Transferencia: {cOrigen.Nombre} ➔ {cDestino.Nombre}",
                Valor = model.Valor,
                TipoMovimiento = "TransferenciaInterna",
                CuentaOrigenId = model.CuentaOrigenId,
                CuentaDestinoId = model.CuentaDestinoId,
                Observacion = model.Observacion ?? "Movimiento neutro de liquidez"
            };

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();
        }

        public async Task RealizarAbonoDeudaAsync(AbonoDeudaVM model)
        {
            var deuda = await _context.Deudas.FindAsync(model.DeudaId);
            var cOrigen = await _context.Cuentas.FindAsync(model.CuentaOrigenId);

            if (deuda == null || cOrigen == null)
                throw new InvalidOperationException("Deuda o Cuenta Origen no válida.");

            if (cOrigen.SaldoActual < model.ValorTotal)
                throw new InvalidOperationException($"Fondos insuficientes: La cuenta '{cOrigen.Nombre}' solo dispone de ${cOrigen.SaldoActual:N2} COP y el abono total es de ${model.ValorTotal:N2} COP.");

            // Descuento de cuenta origen
            cOrigen.SaldoActual -= model.ValorTotal;

            // Abono a capital reduce la deuda
            deuda.SaldoPendiente -= model.AbonoCapital;
            if (deuda.SaldoPendiente <= 0)
            {
                deuda.SaldoPendiente = 0;
                deuda.Activa = false;
            }
            deuda.CuotasPagadas += 1;

            var catCapital = await _context.Categorias.FirstOrDefaultAsync(c => c.Nombre.Contains("Deudas (Capital)"));
            var folio = await GenerarProximoFolioAsync();

            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = DateTime.Now,
                Concepto = $"Abono a {deuda.Acreedor} (Cap: ${model.AbonoCapital:N0} | Int: ${model.PagoInteres:N0})",
                Valor = model.ValorTotal,
                TipoMovimiento = "AbonoDeuda",
                CuentaOrigenId = model.CuentaOrigenId,
                DeudaId = model.DeudaId,
                CategoriaId = catCapital?.Id,
                ComponenteCapital = model.AbonoCapital,
                ComponenteInteres = model.PagoInteres,
                Observacion = model.Observacion ?? "Abono bifurcado capital vs interés"
            };

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();
        }

        public async Task<CierreContable> GenerarCierreQuincenalAsync(string dictamen)
        {
            var dashboard = await GetDashboardVMAsync();
            var quincena = DateTime.Now.Day <= 15 ? "Q1" : "Q2";
            var folio = $"RF-CIERRE-{DateTime.Now.Year}-{DateTime.Now.Month:D2}-{quincena}";

            var cierre = new CierreContable
            {
                FolioCierre = folio,
                FechaCierre = DateTime.Now,
                TipoCierre = "Quincenal",
                TotalActivos = dashboard.CuantoDineroTengo,
                TotalPasivos = dashboard.CuantoDebo,
                PatrimonioNeto = dashboard.PatrimonioNeto,
                LiquidezDisponible = dashboard.LiquidezDisponibleHoy,
                TotalIngresosPeriodo = dashboard.IngresosTotalesPeriodo,
                TotalGastosPeriodo = dashboard.GastosComprometidos,
                DictamenAuditoria = dictamen,
                EstadoAuditoria = "Conciliación Perfecta"
            };

            _context.CierresContables.Add(cierre);
            await _context.SaveChangesAsync();
            return cierre;
        }

        public async Task<List<Cuenta>> GetCuentasAsync() => await _context.Cuentas.OrderByDescending(c => c.Activa).ThenBy(c => c.Nombre).ToListAsync();
        
        public async Task<Cuenta?> GetCuentaByIdAsync(int id) => await _context.Cuentas.FindAsync(id);

        public async Task<Cuenta> CrearCuentaAsync(Cuenta cuenta, decimal saldoInicial, string? observacionSaldoInicial = null)
        {
            if (string.IsNullOrWhiteSpace(cuenta.Nombre))
            {
                throw new InvalidOperationException("El nombre de la cuenta es obligatorio.");
            }

            cuenta.SaldoActual = saldoInicial;
            cuenta.Activa = true;
            if (string.IsNullOrWhiteSpace(cuenta.ColorHex)) cuenta.ColorHex = "#10B981";
            if (string.IsNullOrWhiteSpace(cuenta.Icono)) cuenta.Icono = "bi-wallet2";

            _context.Cuentas.Add(cuenta);
            await _context.SaveChangesAsync();

            // Si tiene saldo inicial > 0, registrar trazabilidad contable
            if (saldoInicial > 0)
            {
                var folio = await GenerarProximoFolioAsync();
                var movInicial = new Movimiento
                {
                    Folio = folio,
                    Fecha = DateTime.Now,
                    Concepto = $"Saldo Inicial: {cuenta.Nombre}",
                    Valor = saldoInicial,
                    TipoMovimiento = "Ingreso",
                    CuentaDestinoId = cuenta.Id,
                    Observacion = string.IsNullOrWhiteSpace(observacionSaldoInicial) 
                        ? $"Apertura y parametrización de cuenta {cuenta.Nombre}" 
                        : observacionSaldoInicial.Trim()
                };
                _context.Movimientos.Add(movInicial);
                await _context.SaveChangesAsync();
            }

            return cuenta;
        }

        public async Task<Cuenta> ActualizarCuentaAsync(Cuenta cuenta)
        {
            var existente = await _context.Cuentas.FindAsync(cuenta.Id)
                ?? throw new InvalidOperationException("Cuenta bancaria no encontrada.");

            if (string.IsNullOrWhiteSpace(cuenta.Nombre))
            {
                throw new InvalidOperationException("El nombre de la cuenta es obligatorio.");
            }

            existente.Nombre = cuenta.Nombre.Trim();
            existente.TipoCuenta = cuenta.TipoCuenta;
            existente.NumeroCuenta = cuenta.NumeroCuenta?.Trim();
            existente.TasaRendimientoAnual = cuenta.TasaRendimientoAnual;
            existente.EsExentaGMF = cuenta.EsExentaGMF;
            existente.ColorHex = string.IsNullOrWhiteSpace(cuenta.ColorHex) ? "#10B981" : cuenta.ColorHex;
            existente.Icono = string.IsNullOrWhiteSpace(cuenta.Icono) ? "bi-wallet2" : cuenta.Icono;
            existente.Activa = cuenta.Activa;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task CambiarEstadoCuentaAsync(int id)
        {
            var cuenta = await _context.Cuentas.FindAsync(id);
            if (cuenta != null)
            {
                cuenta.Activa = !cuenta.Activa;
                await _context.SaveChangesAsync();
            }
        }

        public async Task EliminarCuentaAsync(int id)
        {
            var cuenta = await _context.Cuentas.FindAsync(id);
            if (cuenta == null) return;

            // Validar si tiene movimientos asociados
            bool tieneMovimientos = await _context.Movimientos.AnyAsync(m => m.CuentaOrigenId == id || m.CuentaDestinoId == id);
            if (tieneMovimientos)
            {
                throw new InvalidOperationException($"No se puede eliminar la cuenta '{cuenta.Nombre}' porque ya contiene movimientos en el Libro Diario. Puedes desactivarla para ocultarla sin perder la trazabilidad.");
            }

            _context.Cuentas.Remove(cuenta);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Deuda>> GetDeudasAsync(bool soloActivas = true)
        {
            var query = _context.Deudas.AsQueryable();
            if (soloActivas)
            {
                query = query.Where(d => d.Activa && d.SaldoPendiente > 0);
            }
            return await query.OrderByDescending(d => d.SaldoPendiente).ToListAsync();
        }

        public async Task<Deuda?> GetDeudaByIdAsync(int id) => await _context.Deudas.FindAsync(id);

        public async Task<Deuda> CrearDeudaAsync(Deuda model)
        {
            if (string.IsNullOrWhiteSpace(model.Acreedor))
            {
                throw new InvalidOperationException("El nombre del acreedor o entidad es obligatorio.");
            }

            model.Activa = model.SaldoPendiente > 0;
            _context.Deudas.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<Deuda> ActualizarDeudaAsync(Deuda model)
        {
            var existente = await _context.Deudas.FindAsync(model.Id)
                ?? throw new InvalidOperationException("Deuda no encontrada.");

            existente.Acreedor = model.Acreedor.Trim();
            existente.TipoDeuda = model.TipoDeuda;
            existente.SaldoPendiente = model.SaldoPendiente;
            existente.CuotaMensualEstimada = model.CuotaMensualEstimada;
            existente.TasaInteresAnual = model.TasaInteresAnual;
            existente.TotalCuotas = model.TotalCuotas;
            existente.CuotasPagadas = model.CuotasPagadas;
            existente.DiaCorte = model.DiaCorte;
            existente.CupoTotal = model.CupoTotal;
            existente.CupoDisponible = model.CupoDisponible;
            existente.Observacion = model.Observacion?.Trim();
            existente.Activa = model.SaldoPendiente > 0 && model.Activa;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task EliminarDeudaAsync(int id)
        {
            var deuda = await _context.Deudas.FindAsync(id);
            if (deuda == null) return;

            // Ocultar / desactivar de la sección de deudas para mantener intacto el Libro Diario
            deuda.Activa = false;
            deuda.SaldoPendiente = 0;

            await _context.SaveChangesAsync();
        }
        public async Task<List<CuentaPorCobrar>> GetCarteraAsync() => 
            await _context.CuentasPorCobrar
                .OrderBy(c => c.Estado == "Activa" ? 0 : 1)
                .ThenBy(c => c.Deudor)
                .ToListAsync();

        public async Task<List<Categoria>> GetCategoriasAsync() => 
            await _context.Categorias
                .OrderBy(c => c.Tipo)
                .ThenBy(c => c.Nombre)
                .ToListAsync();

        public async Task<Categoria?> GetCategoriaByIdAsync(int id) => await _context.Categorias.FindAsync(id);

        public async Task<Categoria> CrearCategoriaAsync(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new InvalidOperationException("El nombre de la categoría es obligatorio.");
            }

            var existe = await _context.Categorias.AnyAsync(c => c.Nombre.ToLower() == categoria.Nombre.Trim().ToLower() && c.Tipo == categoria.Tipo);
            if (existe)
            {
                throw new InvalidOperationException($"Ya existe una categoría '{categoria.Nombre}' bajo el tipo '{categoria.Tipo}'.");
            }

            categoria.Nombre = categoria.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(categoria.Icono)) categoria.Icono = "bi-tag";
            if (string.IsNullOrWhiteSpace(categoria.ColorHex)) categoria.ColorHex = "#6B7280";

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria> ActualizarCategoriaAsync(Categoria categoria)
        {
            var existente = await _context.Categorias.FindAsync(categoria.Id)
                ?? throw new InvalidOperationException("Categoría no encontrada.");

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                throw new InvalidOperationException("El nombre de la categoría es obligatorio.");
            }

            existente.Nombre = categoria.Nombre.Trim();
            existente.Tipo = categoria.Tipo;
            existente.Icono = string.IsNullOrWhiteSpace(categoria.Icono) ? "bi-tag" : categoria.Icono;
            existente.ColorHex = string.IsNullOrWhiteSpace(categoria.ColorHex) ? "#6B7280" : categoria.ColorHex;
            existente.EsEsencial = categoria.EsEsencial;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task EliminarCategoriaAsync(int id)
        {
            var cat = await _context.Categorias.FindAsync(id);
            if (cat == null) return;

            bool tieneMovimientos = await _context.Movimientos.AnyAsync(m => m.CategoriaId == id);
            if (tieneMovimientos)
            {
                throw new InvalidOperationException($"No es posible eliminar la categoría '{cat.Nombre}' porque ya existen movimientos contables asociados a ella.");
            }

            bool tieneGastosFijos = await _context.GastosFijos.AnyAsync(g => g.CategoriaId == id);
            if (tieneGastosFijos)
            {
                throw new InvalidOperationException($"No es posible eliminar la categoría '{cat.Nombre}' porque está configurada en uno o más Gastos Fijos.");
            }

            _context.Categorias.Remove(cat);
            await _context.SaveChangesAsync();
        }

        public async Task<List<MantenimientoVehiculo>> GetMantenimientosMotoAsync()
        {
            return await _context.MantenimientosVehiculo
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task RegistrarMantenimientoMotoAsync(string concepto, decimal costo, string trazabilidad)
        {
            var mant = new MantenimientoVehiculo
            {
                Vehiculo = "Moto XR150L",
                Fecha = DateTime.Now,
                Concepto = concepto,
                Costo = costo,
                TipoRegistro = "Ejecutado",
                Trazabilidad = trazabilidad
            };

            _context.MantenimientosVehiculo.Add(mant);
            await _context.SaveChangesAsync();
        }

        public async Task<List<GastoFijo>> GetGastosFijosAsync()
        {
            var lista = await _context.GastosFijos
                .Include(g => g.Categoria)
                .Include(g => g.CuentaDebitoSugerida)
                .ToListAsync();

            return lista
                .OrderByDescending(g => g.Activo)
                .ThenBy(g => g.DiasParaVencer)
                .ToList();
        }

        public async Task<GastoFijo?> GetGastoFijoByIdAsync(int id)
        {
            return await _context.GastosFijos
                .Include(g => g.Categoria)
                .Include(g => g.CuentaDebitoSugerida)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<GastoFijo> CrearGastoFijoAsync(GastoFijo model)
        {
            if (!model.EsIndefinido && model.DuracionMeses.HasValue && model.DuracionMeses.Value > 0)
            {
                model.FechaFin = model.FechaInicio.AddMonths(model.DuracionMeses.Value);
            }
            else
            {
                model.FechaFin = null;
                model.EsIndefinido = true;
            }

            _context.GastosFijos.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<GastoFijo> ActualizarGastoFijoAsync(GastoFijo model)
        {
            var existente = await _context.GastosFijos.FindAsync(model.Id);
            if (existente == null) throw new InvalidOperationException("Gasto fijo no encontrado.");

            existente.Nombre = model.Nombre;
            existente.MontoEstimado = model.MontoEstimado;
            existente.Frecuencia = model.Frecuencia;
            existente.DiaPago = model.DiaPago;
            existente.DiaSegundoPago = model.DiaSegundoPago;
            existente.EsIndefinido = model.EsIndefinido;
            existente.DuracionMeses = model.DuracionMeses;
            existente.FechaInicio = model.FechaInicio;
            existente.CategoriaId = model.CategoriaId;
            existente.CuentaDebitoSugeridaId = model.CuentaDebitoSugeridaId;
            existente.Activo = model.Activo;
            existente.Observacion = model.Observacion;

            if (!model.EsIndefinido && model.DuracionMeses.HasValue && model.DuracionMeses.Value > 0)
            {
                existente.FechaFin = model.FechaInicio.AddMonths(model.DuracionMeses.Value);
            }
            else
            {
                existente.FechaFin = null;
                existente.EsIndefinido = true;
            }

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task EliminarGastoFijoAsync(int id)
        {
            var gasto = await _context.GastosFijos.FindAsync(id);
            if (gasto != null)
            {
                _context.GastosFijos.Remove(gasto);
                await _context.SaveChangesAsync();
            }
        }

        public async Task CambiarEstadoGastoFijoAsync(int id)
        {
            var gasto = await _context.GastosFijos.FindAsync(id);
            if (gasto != null)
            {
                gasto.Activo = !gasto.Activo;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Movimiento> PagarGastoFijoAsync(int gastoFijoId, int cuentaId, decimal valor, DateTime fecha, string? observacion)
        {
            var gasto = await _context.GastosFijos.FindAsync(gastoFijoId);
            if (gasto == null) throw new InvalidOperationException("Gasto fijo no encontrado.");

            var cuenta = await _context.Cuentas.FindAsync(cuentaId);
            if (cuenta == null) throw new InvalidOperationException("Cuenta bancaria no encontrada.");

            if (cuenta.SaldoActual < valor)
            {
                throw new InvalidOperationException($"Fondos insuficientes: La cuenta '{cuenta.Nombre}' solo dispone de ${cuenta.SaldoActual:N2} COP y el pago a registrar es de ${valor:N2} COP.");
            }

            // Descontar saldo de la cuenta
            cuenta.SaldoActual -= valor;

            var folio = await GenerarProximoFolioAsync();
            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = fecha,
                Concepto = $"Gasto Fijo: {gasto.Nombre}",
                Valor = valor,
                TipoMovimiento = "Gasto",
                CuentaOrigenId = cuentaId,
                CategoriaId = gasto.CategoriaId,
                Observacion = string.IsNullOrWhiteSpace(observacion) ? $"Pago periódico ({gasto.Frecuencia}) registrado desde el módulo de Gastos Fijos." : observacion
            };

            // Actualizar fecha del último pago en el gasto fijo
            gasto.UltimaFechaPago = fecha;

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();

            return movimiento;
        }

        public async Task<(decimal TotalMensual, decimal TotalQuincenal, int CantidadActivos, int ProximosVencer)> GetResumenGastosFijosAsync()
        {
            var activos = await _context.GastosFijos.Where(g => g.Activo).ToListAsync();

            decimal totalMensual = 0;
            foreach (var g in activos)
            {
                decimal mensual = g.Frecuencia switch
                {
                    "Quincenal" => g.MontoEstimado * 2,
                    "Mensual" => g.MontoEstimado,
                    "Bimestral" => g.MontoEstimado / 2,
                    "Trimestral" => g.MontoEstimado / 3,
                    "Semestral" => g.MontoEstimado / 6,
                    "Anual" => g.MontoEstimado / 12,
                    _ => g.MontoEstimado
                };
                totalMensual += mensual;
            }

            decimal totalQuincenal = totalMensual / 2;
            int cantidadActivos = activos.Count;
            int proximosVencer = activos.Count(g => g.DiasParaVencer >= 0 && g.DiasParaVencer <= 7);

            return (totalMensual, totalQuincenal, cantidadActivos, proximosVencer);
        }

        public async Task AnularMovimientoAsync(int movimientoId, string motivo, string usuarioActual)
        {
            var movimiento = await _context.Movimientos
                .Include(m => m.CuentaOrigen)
                .Include(m => m.CuentaDestino)
                .Include(m => m.Deuda)
                .Include(m => m.CuentaPorCobrar)
                .FirstOrDefaultAsync(m => m.Id == movimientoId);

            if (movimiento == null)
            {
                throw new InvalidOperationException("El movimiento seleccionado no existe.");
            }

            if (movimiento.Anulado)
            {
                throw new InvalidOperationException("Este movimiento ya se encuentra anulado.");
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new InvalidOperationException("Es obligatorio especificar el motivo de anulación para la trazabilidad de auditoría.");
            }

            // Reversión contable rigurosa según el tipo de movimiento
            if (movimiento.TipoMovimiento == "Gasto")
            {
                // Devolver el dinero a la cuenta de origen
                if (movimiento.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(movimiento.CuentaOrigenId.Value);
                    if (cOrigen != null)
                    {
                        cOrigen.SaldoActual += movimiento.Valor;
                    }
                }
            }
            else if (movimiento.TipoMovimiento == "Ingreso" || movimiento.TipoMovimiento == "Rendimiento")
            {
                // Restar el dinero de la cuenta de destino
                if (movimiento.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(movimiento.CuentaDestinoId.Value);
                    if (cDestino != null)
                    {
                        cDestino.SaldoActual -= movimiento.Valor;
                    }
                }
            }
            else if (movimiento.TipoMovimiento == "TransferenciaInterna")
            {
                // Revertir transferencia: devolver a origen y restar de destino
                if (movimiento.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(movimiento.CuentaOrigenId.Value);
                    if (cOrigen != null) cOrigen.SaldoActual += movimiento.Valor;
                }
                if (movimiento.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(movimiento.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual -= movimiento.Valor;
                }
            }
            else if (movimiento.TipoMovimiento == "AbonoDeuda" || movimiento.TipoMovimiento == "PagoDeuda")
            {
                // Revertir abono: devolver dinero a la cuenta y restaurar la deuda
                if (movimiento.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(movimiento.CuentaOrigenId.Value);
                    if (cOrigen != null) cOrigen.SaldoActual += movimiento.Valor;
                }
                if (movimiento.DeudaId.HasValue)
                {
                    var deuda = await _context.Deudas.FindAsync(movimiento.DeudaId.Value);
                    if (deuda != null)
                    {
                        var capital = movimiento.ComponenteCapital ?? movimiento.Valor;
                        deuda.SaldoPendiente += capital;
                        deuda.Activa = true;
                        deuda.CuotasPagadas = Math.Max(0, deuda.CuotasPagadas - 1);
                    }
                }
            }
            else if (movimiento.TipoMovimiento == "PrestamoRecibido")
            {
                // Revertir préstamo recibido: restar dinero entrante y reducir la deuda
                if (movimiento.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(movimiento.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual -= movimiento.Valor;
                }
                if (movimiento.DeudaId.HasValue)
                {
                    var deuda = await _context.Deudas.FindAsync(movimiento.DeudaId.Value);
                    if (deuda != null)
                    {
                        deuda.SaldoPendiente -= movimiento.Valor;
                        if (deuda.SaldoPendiente <= 0) deuda.Activa = false;
                    }
                }
            }
            else if (movimiento.TipoMovimiento == "PrestamoOtorgado")
            {
                // Revertir préstamo otorgado: devolver dinero a la cuenta y descontar de la cartera
                if (movimiento.CuentaOrigenId.HasValue)
                {
                    var cOrigen = await _context.Cuentas.FindAsync(movimiento.CuentaOrigenId.Value);
                    if (cOrigen != null) cOrigen.SaldoActual += movimiento.Valor;
                }
                if (movimiento.CuentaPorCobrarId.HasValue)
                {
                    var cartera = await _context.CuentasPorCobrar.FindAsync(movimiento.CuentaPorCobrarId.Value);
                    if (cartera != null)
                    {
                        cartera.MontoTotalPrestado = Math.Max(0, cartera.MontoTotalPrestado - movimiento.Valor);
                        cartera.SaldoPendiente = Math.Max(0, cartera.SaldoPendiente - movimiento.Valor);
                        if (cartera.SaldoPendiente <= 0) cartera.Estado = "Pagada";
                    }
                }
            }
            else if (movimiento.TipoMovimiento == "CobroCartera")
            {
                // Revertir cobro: restar dinero de la cuenta y restaurar la cuenta por cobrar
                if (movimiento.CuentaDestinoId.HasValue)
                {
                    var cDestino = await _context.Cuentas.FindAsync(movimiento.CuentaDestinoId.Value);
                    if (cDestino != null) cDestino.SaldoActual -= movimiento.Valor;
                }
                if (movimiento.CuentaPorCobrarId.HasValue)
                {
                    var cartera = await _context.CuentasPorCobrar.FindAsync(movimiento.CuentaPorCobrarId.Value);
                    if (cartera != null)
                    {
                        cartera.MontoTotalAbonado = Math.Max(0, cartera.MontoTotalAbonado - movimiento.Valor);
                        cartera.SaldoPendiente += movimiento.Valor;
                        cartera.Estado = "Activa";
                    }
                }
            }

            // Marcar anulación
            movimiento.Anulado = true;
            movimiento.MotivoAnulacion = motivo.Trim();
            movimiento.FechaAnulacion = DateTime.Now;
            movimiento.UsuarioAnulacion = usuarioActual;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            return await _context.Usuarios
                .OrderBy(u => u.Rol == "Administrador" ? 0 : 1)
                .ThenBy(u => u.NombreUsuario)
                .ToListAsync();
        }

        public async Task<Usuario?> GetUsuarioByIdAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task<Usuario> CrearUsuarioAsync(Usuario usuario, string password)
        {
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == usuario.NombreUsuario.ToLower());
            if (existente != null)
            {
                throw new InvalidOperationException($"El nombre de usuario '{usuario.NombreUsuario}' ya se encuentra registrado en el sistema.");
            }

            usuario.PasswordHash = DbInitializer.HashPassword(password);
            usuario.Activo = true;

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task ActualizarUsuarioAsync(Usuario usuario)
        {
            var existente = await _context.Usuarios.FindAsync(usuario.Id);
            if (existente == null) throw new InvalidOperationException("Usuario no encontrado.");

            existente.NombreCompleto = usuario.NombreCompleto;
            existente.Rol = usuario.Rol;
            existente.Activo = usuario.Activo;

            await _context.SaveChangesAsync();
        }

        public async Task CambiarPasswordUsuarioAsync(int usuarioId, string nuevoPassword)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null) throw new InvalidOperationException("Usuario no encontrado.");

            if (string.IsNullOrWhiteSpace(nuevoPassword) || nuevoPassword.Length < 4)
            {
                throw new InvalidOperationException("La nueva contraseña debe tener al menos 4 caracteres.");
            }

            usuario.PasswordHash = DbInitializer.HashPassword(nuevoPassword);
            await _context.SaveChangesAsync();
        }

        public async Task CambiarEstadoUsuarioAsync(int usuarioId)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario != null)
            {
                usuario.Activo = !usuario.Activo;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CuentaPorCobrar?> GetCuentaPorCobrarByIdAsync(int id)
        {
            return await _context.CuentasPorCobrar.FindAsync(id);
        }

        public async Task<Movimiento> PrestarDineroAsync(int? cuentaPorCobrarId, string? nuevoDeudor, decimal monto, int cuentaOrigenId, string concepto, string? observacion, string? telefono = null, int? totalCuotas = null, DateTime? fechaVencimiento = null, string? frecuenciaPago = "Mensual")
        {
            if (monto <= 0) throw new InvalidOperationException("El monto a prestar debe ser mayor a cero.");

            var cOrigen = await _context.Cuentas.FindAsync(cuentaOrigenId) 
                ?? throw new InvalidOperationException("La cuenta de origen seleccionada no existe.");

            if (cOrigen.SaldoActual < monto)
            {
                throw new InvalidOperationException($"Fondos insuficientes en la cuenta {cOrigen.Nombre}. Saldo actual: ${cOrigen.SaldoActual:N2} COP, requerido: ${monto:N2} COP.");
            }

            CuentaPorCobrar? cartera = null;

            if (cuentaPorCobrarId.HasValue && cuentaPorCobrarId.Value > 0)
            {
                // Aumentar deuda a persona existente
                cartera = await _context.CuentasPorCobrar.FindAsync(cuentaPorCobrarId.Value)
                    ?? throw new InvalidOperationException("El deudor seleccionado no existe.");

                cartera.MontoTotalPrestado += monto;
                cartera.SaldoPendiente += monto;
                cartera.FechaUltimoMovimiento = DateTime.Now;
                cartera.Estado = "Activa";

                if (totalCuotas.HasValue && totalCuotas.Value > 0) cartera.TotalCuotas = totalCuotas.Value;
                if (fechaVencimiento.HasValue) cartera.FechaVencimiento = fechaVencimiento.Value;
                if (!string.IsNullOrWhiteSpace(frecuenciaPago)) cartera.FrecuenciaPago = frecuenciaPago;
                if (!string.IsNullOrWhiteSpace(telefono)) cartera.TelefonoContacto = telefono.Trim();
                if (!string.IsNullOrWhiteSpace(observacion)) cartera.Observacion = observacion.Trim();
            }
            else
            {
                // Nueva persona
                if (string.IsNullOrWhiteSpace(nuevoDeudor)) throw new InvalidOperationException("Debe ingresar el nombre de la persona que recibe el préstamo.");

                cartera = new CuentaPorCobrar
                {
                    Deudor = nuevoDeudor.Trim(),
                    Concepto = string.IsNullOrWhiteSpace(concepto) ? $"Préstamo otorgado a {nuevoDeudor.Trim()}" : concepto.Trim(),
                    MontoTotalPrestado = monto,
                    MontoTotalAbonado = 0,
                    SaldoPendiente = monto,
                    FechaRegistro = DateTime.Now,
                    FechaUltimoMovimiento = DateTime.Now,
                    Estado = "Activa",
                    TelefonoContacto = telefono?.Trim(),
                    Observacion = observacion?.Trim(),
                    TotalCuotas = totalCuotas,
                    CuotasPagadas = 0,
                    FechaVencimiento = fechaVencimiento,
                    FrecuenciaPago = string.IsNullOrWhiteSpace(frecuenciaPago) ? "Mensual" : frecuenciaPago
                };
                _context.CuentasPorCobrar.Add(cartera);
                await _context.SaveChangesAsync();
            }

            // Descontar fondos de cuenta origen
            cOrigen.SaldoActual -= monto;

            var folio = await GenerarProximoFolioAsync();
            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = DateTime.Now,
                Concepto = $"Préstamo a {cartera.Deudor}: {concepto.Trim()}",
                Valor = monto,
                TipoMovimiento = "PrestamoOtorgado",
                CuentaOrigenId = cuentaOrigenId,
                CuentaPorCobrarId = cartera.Id,
                Observacion = observacion ?? "Préstamo registrado desde el módulo de Cartera"
            };

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();
            return movimiento;
        }

        public async Task<Movimiento> RegistrarAbonoCarteraAsync(int cuentaPorCobrarId, decimal monto, int cuentaDestinoId, string concepto, string? observacion, int? cuotasAbonadas = 1, DateTime? proximaFechaVencimiento = null)
        {
            if (monto <= 0) throw new InvalidOperationException("El valor del abono debe ser mayor a cero.");

            var cartera = await _context.CuentasPorCobrar.FindAsync(cuentaPorCobrarId)
                ?? throw new InvalidOperationException("La cuenta por cobrar no existe.");

            var cDestino = await _context.Cuentas.FindAsync(cuentaDestinoId)
                ?? throw new InvalidOperationException("La cuenta de destino no existe.");

            if (monto > cartera.SaldoPendiente)
            {
                throw new InvalidOperationException($"El valor del abono (${monto:N2} COP) supera el saldo pendiente adeudado por {cartera.Deudor} (${cartera.SaldoPendiente:N2} COP).");
            }

            // Aumentar saldo en cuenta donde entra el dinero
            cDestino.SaldoActual += monto;

            // Actualizar cuenta por cobrar
            cartera.MontoTotalAbonado += monto;
            cartera.SaldoPendiente -= monto;
            if (cartera.SaldoPendiente <= 0)
            {
                cartera.SaldoPendiente = 0;
                cartera.Estado = "Pagada";
                if (cartera.TotalCuotas.HasValue)
                {
                    cartera.CuotasPagadas = cartera.TotalCuotas.Value;
                }
            }
            else
            {
                int incremento = cuotasAbonadas.HasValue && cuotasAbonadas.Value > 0 ? cuotasAbonadas.Value : 1;
                cartera.CuotasPagadas = (cartera.CuotasPagadas ?? 0) + incremento;
            }

            if (proximaFechaVencimiento.HasValue)
            {
                cartera.FechaVencimiento = proximaFechaVencimiento.Value;
            }
            else if (cartera.FechaVencimiento.HasValue && cartera.Estado == "Activa")
            {
                // Si no se especifica una nueva fecha, se proyecta según frecuencia
                cartera.FechaVencimiento = cartera.FrecuenciaPago switch
                {
                    "Semanal" => cartera.FechaVencimiento.Value.AddDays(7),
                    "Quincenal" => cartera.FechaVencimiento.Value.AddDays(15),
                    "Mensual" => cartera.FechaVencimiento.Value.AddMonths(1),
                    _ => cartera.FechaVencimiento.Value.AddMonths(1)
                };
            }

            cartera.FechaUltimoMovimiento = DateTime.Now;

            var folio = await GenerarProximoFolioAsync();
            var movimiento = new Movimiento
            {
                Folio = folio,
                Fecha = DateTime.Now,
                Concepto = $"Abono recibido de {cartera.Deudor}: {(string.IsNullOrWhiteSpace(concepto) ? "Abono a deuda" : concepto.Trim())}",
                Valor = monto,
                TipoMovimiento = "CobroCartera",
                CuentaDestinoId = cuentaDestinoId,
                CuentaPorCobrarId = cartera.Id,
                Observacion = observacion ?? "Abono registrado desde el módulo de Cartera"
            };

            _context.Movimientos.Add(movimiento);
            await _context.SaveChangesAsync();
            return movimiento;
        }

        public async Task<CuentaPorCobrar> EditarCuentaPorCobrarAsync(int id, string deudor, string concepto, string? observacion, string? telefono, int? totalCuotas = null, int? cuotasPagadas = null, DateTime? fechaVencimiento = null, string? frecuenciaPago = "Mensual")
        {
            var existente = await _context.CuentasPorCobrar.FindAsync(id)
                ?? throw new InvalidOperationException("Cuenta por cobrar no encontrada.");

            if (string.IsNullOrWhiteSpace(deudor)) throw new InvalidOperationException("El nombre del deudor es obligatorio.");

            existente.Deudor = deudor.Trim();
            existente.Concepto = concepto.Trim();
            existente.Observacion = observacion?.Trim();
            existente.TelefonoContacto = telefono?.Trim();
            existente.TotalCuotas = totalCuotas;
            existente.CuotasPagadas = cuotasPagadas ?? 0;
            existente.FechaVencimiento = fechaVencimiento;
            existente.FrecuenciaPago = string.IsNullOrWhiteSpace(frecuenciaPago) ? "Mensual" : frecuenciaPago;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<List<Movimiento>> GetHistorialDeudorAsync(int cuentaPorCobrarId)
        {
            return await _context.Movimientos
                .Include(m => m.CuentaOrigen)
                .Include(m => m.CuentaDestino)
                .Where(m => m.CuentaPorCobrarId == cuentaPorCobrarId)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }
    }
}
