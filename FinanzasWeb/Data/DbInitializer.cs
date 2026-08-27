using FinanzasWeb.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace FinanzasWeb.Data
{
    public static class DbInitializer
    {
        public static void Initialize(FinanzasDbContext context)
        {
            try
            {
                var script = context.Database.GenerateCreateScript();
                var batches = System.Text.RegularExpressions.Regex.Split(
                    script, 
                    @"^\s*GO\s*$", 
                    System.Text.RegularExpressions.RegexOptions.Multiline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                
                foreach (var batch in batches)
                {
                    var trimmed = batch.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed))
                    {
                        try
                        {
                            context.Database.ExecuteSqlRaw(trimmed);
                        }
                        catch
                        {
                            // Ignore if table/constraint/index already exists
                        }
                    }
                }
            }
            catch
            {
                // Fallback
            }

            // 0. Columnas nuevas de Movimientos (Anulación)
            try
            {
                context.Database.ExecuteSqlRaw(@"
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[Movimientos]') AND name = 'Anulado')
                    BEGIN
                        ALTER TABLE [Movimientos] ADD [Anulado] bit NOT NULL CONSTRAINT [DF_Movimientos_Anulado] DEFAULT 0;
                        ALTER TABLE [Movimientos] ADD [MotivoAnulacion] nvarchar(300) NULL;
                        ALTER TABLE [Movimientos] ADD [FechaAnulacion] datetime2 NULL;
                        ALTER TABLE [Movimientos] ADD [UsuarioAnulacion] nvarchar(50) NULL;
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[CuentasPorCobrar]') AND name = 'TotalCuotas')
                    BEGIN
                        ALTER TABLE [CuentasPorCobrar] ADD [TotalCuotas] int NULL;
                        ALTER TABLE [CuentasPorCobrar] ADD [CuotasPagadas] int NULL CONSTRAINT [DF_CuentasPorCobrar_CuotasPagadas] DEFAULT 0;
                        ALTER TABLE [CuentasPorCobrar] ADD [FechaVencimiento] datetime2 NULL;
                        ALTER TABLE [CuentasPorCobrar] ADD [FrecuenciaPago] nvarchar(30) NULL CONSTRAINT [DF_CuentasPorCobrar_FrecuenciaPago] DEFAULT N'Mensual';
                    END
                ");
            }
            catch { }

            // 0.1. Usuarios del Sistema
            var usuarioAndres = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == "andres");
            if (usuarioAndres == null)
            {
                usuarioAndres = new Usuario
                {
                    NombreUsuario = "andres",
                    PasswordHash = HashPassword("1143962290"),
                    NombreCompleto = "ANDRES",
                    Rol = "Administrador",
                    Activo = true
                };
                context.Usuarios.Add(usuarioAndres);
            }
            else
            {
                usuarioAndres.Rol = "Administrador";
                usuarioAndres.PasswordHash = HashPassword("1143962290");
            }

            // Cajeros operativos
            var cajeros = new[]
            {
                new { User = "caja1", Nombre = "Caja 1 - Operativa" },
                new { User = "caja2", Nombre = "Caja 2 - Operativa" },
                new { User = "caja3", Nombre = "Caja 3 - Operativa" }
            };

            foreach (var c in cajeros)
            {
                var usuarioCaja = context.Usuarios.FirstOrDefault(u => u.NombreUsuario == c.User);
                if (usuarioCaja == null)
                {
                    context.Usuarios.Add(new Usuario
                    {
                        NombreUsuario = c.User,
                        PasswordHash = HashPassword("Caja2026*!"),
                        NombreCompleto = c.Nombre,
                        Rol = "Cajero",
                        Activo = true
                    });
                }
            }
            context.SaveChanges();

            // 1. Cuentas
            if (!context.Cuentas.Any())
            {
                var cuentas = new Cuenta[]
                {
                    new Cuenta { Nombre = "Efectivo Físico (Caja Maestra)", TipoCuenta = "Efectivo", SaldoActual = -73000.00m, ColorHex = "#10B981", Icono = "bi-cash-stack" },
                    new Cuenta { Nombre = "Ualá (Cuenta Remunerada 5% E.A.)", TipoCuenta = "CuentaRemunerada", SaldoActual = 565.90m, TasaRendimientoAnual = 5.00m, ColorHex = "#EC4899", Icono = "bi-bank" },
                    new Cuenta { Nombre = "Nequi", TipoCuenta = "BilleteraDigital", SaldoActual = 0.00m, EsExentaGMF = true, ColorHex = "#8B5CF6", Icono = "bi-phone" },
                    new Cuenta { Nombre = "Nubank (Cuenta de Ahorros)", TipoCuenta = "CuentaAhorros", SaldoActual = 0.00m, ColorHex = "#A855F7", Icono = "bi-credit-card-2-front" },
                    new Cuenta { Nombre = "Bancolombia", TipoCuenta = "Banco", SaldoActual = 2200000.00m, ColorHex = "#F59E0B", Icono = "bi-building" },
                    new Cuenta { Nombre = "Banco de Bogotá", TipoCuenta = "Banco", SaldoActual = 0.00m, ColorHex = "#3B82F6", Icono = "bi-building" }
                };

                context.Cuentas.AddRange(cuentas);
                context.SaveChanges();
            }

            // 2. Categorías
            if (!context.Categorias.Any())
            {
                var categorias = new Categoria[]
                {
                    new Categoria { Nombre = "Alimentación / Víveres", Tipo = "GastoFijo", Icono = "bi-cart4", ColorHex = "#EF4444", EsEsencial = true },
                    new Categoria { Nombre = "Transporte / Gasolina", Tipo = "GastoVariable", Icono = "bi-fuel-pump", ColorHex = "#F59E0B", EsEsencial = true },
                    new Categoria { Nombre = "Mantenimiento Moto (XR150L)", Tipo = "GastoVariable", Icono = "bi-wrench-adjustable", ColorHex = "#6366F1", EsEsencial = true },
                    new Categoria { Nombre = "Comunicaciones / Plan Móvil", Tipo = "GastoFijo", Icono = "bi-phone-vibrate", ColorHex = "#06B6D4", EsEsencial = true },
                    new Categoria { Nombre = "Servicios Públicos / Internet", Tipo = "GastoFijo", Icono = "bi-wifi", ColorHex = "#3B82F6", EsEsencial = true },
                    new Categoria { Nombre = "Pago de Deudas (Capital)", Tipo = "Deuda", Icono = "bi-arrow-down-circle-fill", ColorHex = "#10B981", EsEsencial = true },
                    new Categoria { Nombre = "Intereses / Costo Financiero", Tipo = "GastoFijo", Icono = "bi-percent", ColorHex = "#DC2626", EsEsencial = true },
                    new Categoria { Nombre = "Impuestos y GMF (4x1000)", Tipo = "GastoVariable", Icono = "bi-receipt-cutoff", ColorHex = "#9CA3AF", EsEsencial = false },
                    new Categoria { Nombre = "Consumos Personales / Varios", Tipo = "GastoVariable", Icono = "bi-bag-heart", ColorHex = "#F43F5E", EsEsencial = false },
                    new Categoria { Nombre = "Salud / Emergencias", Tipo = "GastoVariable", Icono = "bi-activity", ColorHex = "#E11D48", EsEsencial = true },
                    new Categoria { Nombre = "Ocio / Salidas", Tipo = "GastoVariable", Icono = "bi-cup-hot", ColorHex = "#8B5CF6", EsEsencial = false },
                    
                    // Ingresos
                    new Categoria { Nombre = "Salario Base Operativo", Tipo = "Ingreso", Icono = "bi-briefcase", ColorHex = "#10B981", EsEsencial = false },
                    new Categoria { Nombre = "Ingreso Extraordinario / Regalo", Tipo = "Ingreso", Icono = "bi-gift", ColorHex = "#34D399", EsEsencial = false },
                    new Categoria { Nombre = "Rendimientos Financieros", Tipo = "Ingreso", Icono = "bi-graph-up-arrow", ColorHex = "#6EE7B7", EsEsencial = false },
                    new Categoria { Nombre = "Venta Cursos / XCOLNET", Tipo = "Ingreso", Icono = "bi-laptop", ColorHex = "#60A5FA", EsEsencial = false }
                };

                context.Categorias.AddRange(categorias);
                context.SaveChanges();
            }

            // 3. Deudas (Pasivos)
            if (!context.Deudas.Any())
            {
                var deudas = new Deuda[]
                {
                    new Deuda { Acreedor = "Banco Agrario", TipoDeuda = "PrestamoTradicional", SaldoPendiente = 5533845.00m, CuotaMensualEstimada = 300000.00m, TasaInteresAnual = 17.20m, TotalCuotas = 36, CuotasPagadas = 1, Observacion = "Crédito libre inversión Banco Agrario" },
                    new Deuda { Acreedor = "Préstamo Nubank", TipoDeuda = "PrestamoTradicional", SaldoPendiente = 3941102.43m, CuotaMensualEstimada = 100000.00m, TotalCuotas = 48, CuotasPagadas = 1, Observacion = "Préstamo personal Nubank (48 cuotas)" },
                    new Deuda { Acreedor = "Tarjeta de Crédito Nubank", TipoDeuda = "TarjetaCredito", SaldoPendiente = 398664.25m, CuotaMensualEstimada = 0.00m, CupoTotal = 400000.00m, CupoDisponible = 1335.75m, DiaCorte = 20, Observacion = "Tarjeta de crédito revolvente Nu (Corte día 20)" },
                    new Deuda { Acreedor = "Don Diego", TipoDeuda = "TerceroInformal", SaldoPendiente = 400000.00m, CuotaMensualEstimada = 0.00m, Observacion = "Préstamo personal Don Diego (+$100k)" },
                    new Deuda { Acreedor = "Denia", TipoDeuda = "TerceroInformal", SaldoPendiente = 100000.00m, CuotaMensualEstimada = 0.00m, Observacion = "Préstamo informal recibido de Denia" },
                    new Deuda { Acreedor = "Jhoana (Préstamo Recibido)", TipoDeuda = "Familiar", SaldoPendiente = 100000.00m, CuotaMensualEstimada = 0.00m, Observacion = "Préstamo recibido de Jhoana (Saldado a $100k)" },
                    new Deuda { Acreedor = "Papá", TipoDeuda = "Familiar", SaldoPendiente = 50000.00m, CuotaMensualEstimada = 0.00m, Observacion = "Apoyo familiar" },
                    new Deuda { Acreedor = "Paola", TipoDeuda = "Familiar", SaldoPendiente = 50000.00m, CuotaMensualEstimada = 0.00m, Observacion = "Apoyo familiar" }
                };

                context.Deudas.AddRange(deudas);
                context.SaveChanges();
            }

            // 4. Cuentas por Cobrar (Cartera a favor)
            if (!context.CuentasPorCobrar.Any())
            {
                var cartera = new CuentaPorCobrar[]
                {
                    new CuentaPorCobrar { Deudor = "Jhoana", Concepto = "Saldo pendiente a favor tras abonos", SaldoPendiente = 130000.00m, Estado = "Activa", Observacion = "Cuenta por cobrar acumulada Jhoana ($147k - $17k abono)" },
                    new CuentaPorCobrar { Deudor = "Gerson Primeo", Concepto = "Servicios prestados", SaldoPendiente = 40000.00m, Estado = "Activa", Observacion = "Cobro pendiente Gerson" }
                };

                context.CuentasPorCobrar.AddRange(cartera);
                context.SaveChanges();
            }

            // 5. Mantenimientos Moto XR150L (Hoja de Vida)
            if (!context.MantenimientosVehiculo.Any())
            {
                var mantenimientos = new MantenimientoVehiculo[]
                {
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 7, 30), Concepto = "Cambio de aceite preventivo", Costo = 43000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-07-013" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 6), Concepto = "Reparación de pinchazo", Costo = 20000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-009" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 14), Concepto = "Pastillas de freno delanteras (Seguridad)", Costo = 32000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-024" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 14), Concepto = "Revisión y diagnóstico mecánico", Costo = 5000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-025" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 15), Concepto = "Compra de disco de freno", Costo = 70000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-036" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 15), Concepto = "Mano de obra (puesta de disco)", Costo = 18000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-037" },
                    new MantenimientoVehiculo { Vehiculo = "Moto XR150L", Fecha = new DateTime(2026, 8, 15), Concepto = "Mano de obra (instalación pastillas)", Costo = 15000.00m, TipoRegistro = "Ejecutado", Trazabilidad = "RF-2026-08-038" }
                };

                context.MantenimientosVehiculo.AddRange(mantenimientos);
                context.SaveChanges();
            }

            // 6. Cierre Inicial
            if (!context.CierresContables.Any())
            {
                var cierreInicial = new CierreContable
                {
                    FolioCierre = "RF-CIERRE-2026-08-Q1",
                    FechaCierre = new DateTime(2026, 8, 15),
                    TipoCierre = "Quincenal",
                    TotalActivos = 2297565.90m,
                    TotalPasivos = 10623611.68m,
                    PatrimonioNeto = -8326045.78m,
                    LiquidezDisponible = 2127565.90m,
                    TotalIngresosPeriodo = 2416000.72m,
                    TotalGastosPeriodo = 352000.00m,
                    DictamenAuditoria = "Gerente, el sistema está 100% auditado. Se registró el ingreso quincenal de $2.200.000 a Bancolombia y los mantenimientos de seguridad de la moto XR150L al centavo.",
                    EstadoAuditoria = "Conciliación Perfecta"
                };

                context.CierresContables.Add(cierreInicial);
                context.SaveChanges();
            }

            // 7. Gastos Fijos Periódicos
            if (!context.GastosFijos.Any())
            {
                var catMovil = context.Categorias.FirstOrDefault(c => c.Nombre.Contains("Plan Móvil"));
                var catInternet = context.Categorias.FirstOrDefault(c => c.Nombre.Contains("Servicios Públicos"));
                var catAlimentacion = context.Categorias.FirstOrDefault(c => c.Nombre.Contains("Alimentación"));
                var cuentaBancolombia = context.Cuentas.FirstOrDefault(c => c.Nombre.Contains("Bancolombia"));
                var cuentaUala = context.Cuentas.FirstOrDefault(c => c.Nombre.Contains("Ualá"));

                var gastosFijos = new GastoFijo[]
                {
                    new GastoFijo
                    {
                        Nombre = "Plan Móvil Claro (Pospago)",
                        MontoEstimado = 45000.00m,
                        Frecuencia = "Mensual",
                        DiaPago = 15,
                        EsIndefinido = true,
                        FechaInicio = new DateTime(2026, 1, 1),
                        CategoriaId = catMovil?.Id,
                        CuentaDebitoSugeridaId = cuentaBancolombia?.Id,
                        Activo = true,
                        UltimaFechaPago = new DateTime(2026, 8, 15),
                        Observacion = "Plan ilimitado de llamadas e internet móvil"
                    },
                    new GastoFijo
                    {
                        Nombre = "Servicio de Internet & Fibra Óptica",
                        MontoEstimado = 75000.00m,
                        Frecuencia = "Mensual",
                        DiaPago = 20,
                        EsIndefinido = true,
                        FechaInicio = new DateTime(2026, 1, 1),
                        CategoriaId = catInternet?.Id,
                        CuentaDebitoSugeridaId = cuentaBancolombia?.Id,
                        Activo = true,
                        UltimaFechaPago = new DateTime(2026, 7, 20),
                        Observacion = "Conexión principal de hogar y oficina"
                    },
                    new GastoFijo
                    {
                        Nombre = "Mercado Quincenal (Víveres Base)",
                        MontoEstimado = 150000.00m,
                        Frecuencia = "Quincenal",
                        DiaPago = 15,
                        DiaSegundoPago = 30,
                        EsIndefinido = true,
                        FechaInicio = new DateTime(2026, 1, 1),
                        CategoriaId = catAlimentacion?.Id,
                        CuentaDebitoSugeridaId = cuentaBancolombia?.Id,
                        Activo = true,
                        UltimaFechaPago = new DateTime(2026, 8, 15),
                        Observacion = "Presupuesto fijo de alimentación quincenal"
                    }
                };

                context.GastosFijos.AddRange(gastosFijos);
                context.SaveChanges();
            }
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
