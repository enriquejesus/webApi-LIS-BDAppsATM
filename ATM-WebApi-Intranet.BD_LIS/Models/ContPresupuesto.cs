using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPresupuesto
{
    public int IdAnio { get; set; }

    public int IdCuenta { get; set; }

    public int IdConfigcuenta { get; set; }

    public int IdClasificacion { get; set; }

    public decimal PresActual1 { get; set; }

    public decimal PresOriginal1 { get; set; }

    public decimal PresActual2 { get; set; }

    public decimal PresOriginal2 { get; set; }

    public decimal PresActual3 { get; set; }

    public decimal PresOriginal3 { get; set; }

    public decimal PresActual4 { get; set; }

    public decimal PresOriginal4 { get; set; }

    public decimal PresActual5 { get; set; }

    public decimal PresOriginal5 { get; set; }

    public decimal PresActual6 { get; set; }

    public decimal PresOriginal6 { get; set; }

    public decimal PresActual7 { get; set; }

    public decimal PresOriginal7 { get; set; }

    public decimal PresActual8 { get; set; }

    public decimal PresOriginal8 { get; set; }

    public decimal PresActual9 { get; set; }

    public decimal PresOriginal9 { get; set; }

    public decimal PresActual10 { get; set; }

    public decimal PresOriginal10 { get; set; }

    public decimal PresActual11 { get; set; }

    public decimal PresOriginal11 { get; set; }

    public decimal PresActual12 { get; set; }

    public decimal PresOriginal12 { get; set; }

    public int IdCentrocosto { get; set; }

    public int? IdEmpresa { get; set; }

    public int? IdContPresupuestosCentrocosto { get; set; }

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContPresupuestosCentrocosto? IdContPresupuestosCentrocostoNavigation { get; set; }

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual Empresa? IdEmpresaNavigation { get; set; }
}
