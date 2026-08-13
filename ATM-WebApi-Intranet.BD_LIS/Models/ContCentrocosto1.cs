using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCentrocosto1
{
    public int IdCentrocosto { get; set; }

    public int TipoCentrocosto { get; set; }

    public string Centrocosto { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime? FechaActivacion { get; set; }

    public DateTime? FechaDesactivacion { get; set; }

    public int IdCentrocostoClase { get; set; }

    public int IdConfigcuenta { get; set; }

    public int? IdBasectrocosto { get; set; }

    public string? Alias { get; set; }

    public virtual ICollection<BancoChequeDetalle> BancoChequeDetalles { get; set; } = new List<BancoChequeDetalle>();

    public virtual ICollection<CAcuseRecibo> CAcuseRecibos { get; set; } = new List<CAcuseRecibo>();

    public virtual ICollection<CAsientosGtosv> CAsientosGtosvs { get; set; } = new List<CAsientosGtosv>();

    public virtual ICollection<ContEjercicioCentrocostoDet> ContEjercicioCentrocostoDets { get; set; } = new List<ContEjercicioCentrocostoDet>();

    public virtual ICollection<ContPolizaSeriesdet> ContPolizaSeriesdets { get; set; } = new List<ContPolizaSeriesdet>();

    public virtual ICollection<ContPolizadet> ContPolizadets { get; set; } = new List<ContPolizadet>();

    public virtual ICollection<ContPresupuestosCentrocostoDet> ContPresupuestosCentrocostoDets { get; set; } = new List<ContPresupuestosCentrocostoDet>();

    public virtual ContCentrocostoClase IdCentrocostoClaseNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContTipoCentrocosto TipoCentrocostoNavigation { get; set; } = null!;
}
