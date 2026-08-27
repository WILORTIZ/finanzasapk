namespace FinanzasWeb.Models.ViewModels
{
    public class DashboardVM
    {
        // 3 Preguntas Clave del Auditor
        public decimal CuantoDineroTengo { get; set; } // Liquidez disponible + Cartera + Activos Fijos
        public decimal LiquidezDisponibleHoy { get; set; } // Efectivo + Bancos/Billeteras
        public decimal CarteraExigible { get; set; } // Cuentas por cobrar a favor
        
        public decimal CuantoDebo { get; set; } // Pasivos Totales (Banco Agrario, Nu, Terceros)
        public decimal DeudaTradicional { get; set; } // Prestamos cuota fija
        public decimal DeudaTarjetaCredito { get; set; } // Tarjeta Nu
        public decimal DeudaTerceros { get; set; } // Don Diego, Denia, Papá, Paola, Jhoana

        public decimal GastosComprometidos { get; set; } // Gastos ejecutados + fijos presupuestados
        public decimal GastosEjecutadosPeriodo { get; set; }
        public decimal IngresosTotalesPeriodo { get; set; }

        public decimal PatrimonioNeto { get; set; } // Activos - Pasivos

        // Metas y KPIs
        public decimal MetaFondoEmergencia { get; set; } = 2500000m;
        public decimal SaldoFondoEmergencia { get; set; }
        public double PorcentajeFondoEmergencia => MetaFondoEmergencia > 0 ? (double)(SaldoFondoEmergencia / MetaFondoEmergencia) * 100 : 0;

        public decimal MetaLiquidez { get; set; } = 1000000m;
        public double PorcentajeLiquidez => MetaLiquidez > 0 ? (double)(LiquidezDisponibleHoy / MetaLiquidez) * 100 : 0;

        public double PorcentajeCargaFinanciera { get; set; } // % Deuda vs Ingreso
        public double PorcentajeUsoTarjetaNu { get; set; } // % Cupo Nu usado (Alerta >30%)

        public List<Cuenta> Cuentas { get; set; } = new();
        public List<Deuda> Deudas { get; set; } = new();
        public List<CuentaPorCobrar> CuentasPorCobrar { get; set; } = new();
        public List<Movimiento> UltimosMovimientos { get; set; } = new();
        public List<PresupuestoPeriodo> PresupuestosQuincena { get; set; } = new();
    }
}
