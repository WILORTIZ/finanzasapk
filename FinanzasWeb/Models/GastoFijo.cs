using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanzasWeb.Models
{
    public class GastoFijo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del gasto fijo es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty; // Ej: Plan Móvil Claro, Internet Hogar, Arriendo, Gimnasio, Seguro

        [Required(ErrorMessage = "El monto estimado es obligatorio.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 1000000000, ErrorMessage = "El valor debe ser mayor a cero.")]
        public decimal MontoEstimado { get; set; }

        [Required(ErrorMessage = "La periodicidad es obligatoria.")]
        [StringLength(50)]
        public string Frecuencia { get; set; } = "Mensual"; // Mensual, Quincenal, Bimestral, Trimestral, Semestral, Anual

        [Range(1, 31, ErrorMessage = "El día de pago debe estar entre 1 y 31.")]
        public int DiaPago { get; set; } = 15; // Día del mes sugerido para el pago (ej: día 5, 15, 30)

        [Range(1, 31, ErrorMessage = "El segundo día de pago debe estar entre 1 y 31.")]
        public int? DiaSegundoPago { get; set; } // En caso de ser Quincenal (ej: 15 y 30)

        public bool EsIndefinido { get; set; } = true; // Si es permanente (indefinido)

        [Range(1, 120, ErrorMessage = "La duración en meses debe estar entre 1 y 120.")]
        public int? DuracionMeses { get; set; } // Duración en meses si no es indefinido (ej: 6 meses, 12 meses)

        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; } // Calculado o fijado si no es indefinido

        public int? CategoriaId { get; set; }
        [ForeignKey("CategoriaId")]
        public virtual Categoria? Categoria { get; set; }

        public int? CuentaDebitoSugeridaId { get; set; }
        [ForeignKey("CuentaDebitoSugeridaId")]
        public virtual Cuenta? CuentaDebitoSugerida { get; set; }

        public bool Activo { get; set; } = true;

        [DataType(DataType.Date)]
        public DateTime? UltimaFechaPago { get; set; }

        [StringLength(300)]
        public string? Observacion { get; set; }

        [NotMapped]
        public DateTime ProximoVencimiento
        {
            get
            {
                var hoy = DateTime.Today;
                var anio = hoy.Year;
                var mes = hoy.Month;

                if (Frecuencia == "Quincenal")
                {
                    var dia1 = DiaPago;
                    var dia2 = DiaSegundoPago ?? (DiaPago <= 15 ? DiaPago + 15 : 30);

                    // Normalizar días al límite del mes
                    int maxDiasMes = DateTime.DaysInMonth(anio, mes);
                    int d1 = Math.Min(dia1, maxDiasMes);
                    int d2 = Math.Min(dia2, maxDiasMes);

                    var f1 = new DateTime(anio, mes, Math.Min(d1, d2));
                    var f2 = new DateTime(anio, mes, Math.Max(d1, d2));

                    if (hoy <= f1) return f1;
                    if (hoy <= f2) return f2;

                    // Próximo mes primer día
                    var proxMes = hoy.AddMonths(1);
                    int maxDiasProx = DateTime.DaysInMonth(proxMes.Year, proxMes.Month);
                    return new DateTime(proxMes.Year, proxMes.Month, Math.Min(Math.Min(dia1, dia2), maxDiasProx));
                }
                else
                {
                    int maxDiasMes = DateTime.DaysInMonth(anio, mes);
                    int diaEfectivo = Math.Min(DiaPago, maxDiasMes);
                    var fechaMesActual = new DateTime(anio, mes, diaEfectivo);

                    if (hoy <= fechaMesActual)
                    {
                        return fechaMesActual;
                    }
                    else
                    {
                        int mesesSumar = Frecuencia switch
                        {
                            "Bimestral" => 2,
                            "Trimestral" => 3,
                            "Semestral" => 6,
                            "Anual" => 12,
                            _ => 1 // Mensual
                        };

                        var proxFecha = hoy.AddMonths(mesesSumar);
                        int maxDias = DateTime.DaysInMonth(proxFecha.Year, proxFecha.Month);
                        return new DateTime(proxFecha.Year, proxFecha.Month, Math.Min(DiaPago, maxDias));
                    }
                }
            }
        }

        [NotMapped]
        public int DiasParaVencer
        {
            get
            {
                return (ProximoVencimiento.Date - DateTime.Today).Days;
            }
        }
    }
}
