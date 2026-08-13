using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class MovimientosPatio
{
    public int IdMovimiento { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public bool EsManual { get; set; }

    public string Configuracion { get; set; } = null!;

    public string? Ruta { get; set; }

    public string? Cliente { get; set; }

    public string? Producto { get; set; }

    public bool Cargado { get; set; }

    public string? Operador { get; set; }

    public int? IdEstatusViaje { get; set; }

    public string? DescripcionEstatus { get; set; }

    public DateTime? FechaEstatus { get; set; }

    public int IdPersonalRegistro { get; set; }

    public string NombrePersonalRegistro { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    // ============================================================
    // NUEVOS CAMPOS PARA EL FLUJO DE TRABAJO
    // ============================================================

    // Estatus del movimiento (FK a CatEstatusMovimiento)
    public int IdEstatusActual { get; set; }
    public DateTime? FechaEstatusActual { get; set; }

    // Estado general
    public bool Finalizado { get; set; }
    public DateTime? FechaFinalizacion { get; set; }

    // Estado de liquidación
    public bool EnProcesoLiquidacion { get; set; }
    public DateTime? FechaInicioLiquidacion { get; set; }
    public bool Liquidado { get; set; }
    public DateTime? FechaLiquidacion { get; set; }

    // Totales acumulados
    public decimal TotalCostoAcumulado { get; set; }
    public decimal TotalAbonado { get; set; }
    public decimal SaldoPendiente { get; set; }
    public decimal MontoAjustadoPorLiquidaciones { get; set; }

    // ============================================================
    // RELACIONES (Nuevas)
    // ============================================================

    // Estatus actual
    public virtual CatEstatusMovimiento EstatusActualNavigation { get; set; } = null!;

    // Bitácora del movimiento
    public virtual ICollection<MovimientoBitacora> Bitacora { get; set; } = new List<MovimientoBitacora>();

    // Costos del movimiento
    public virtual ICollection<MovimientoCostos> Costos { get; set; } = new List<MovimientoCostos>();

    // Abonos aplicados
    public virtual ICollection<MovimientoAbono> Abonos { get; set; } = new List<MovimientoAbono>();

    // Descuentos
    public virtual ICollection<MovimientoDescuento> Descuentos { get; set; } = new List<MovimientoDescuento>();

    // Actualizaciones de montos
    public virtual ICollection<MovimientoActualizacionMonto> ActualizacionesMontos { get; set; } = new List<MovimientoActualizacionMonto>();

    // Validación de Tráfico (uno a uno)
    public virtual MovimientoValidacionTrafico? ValidacionTrafico { get; set; }

    // Mantenimiento (uno a uno)
    public virtual MovimientoMantenimiento? Mantenimiento { get; set; }

    // Seguro (uno a uno - opcional)
    public virtual MovimientoSeguro? Seguro { get; set; }

    // ============================================================
    // RELACIONES EXISTENTES
    // ============================================================

    public virtual ICollection<MovimientosPatioDetalleEquipo> Equipos { get; set; } = new List<MovimientosPatioDetalleEquipo>();
    public virtual ICollection<InspeccionDetalleFalla> Fallas { get; set; } = new List<InspeccionDetalleFalla>();
}