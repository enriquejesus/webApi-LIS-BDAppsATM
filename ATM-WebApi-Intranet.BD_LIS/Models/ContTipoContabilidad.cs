using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContTipoContabilidad
{
    public int IdTipocont { get; set; }

    public string TipoContabilidad { get; set; } = null!;

    public int RangoSegmentosInicio { get; set; }

    public int RangoSegmentosFinal { get; set; }

    public virtual ICollection<ContConfigReporte> ContConfigReportes { get; set; } = new List<ContConfigReporte>();

    public virtual ICollection<ContConfigcuentum> ContConfigcuenta { get; set; } = new List<ContConfigcuentum>();

    public virtual ICollection<ContModulo> ContModulos { get; set; } = new List<ContModulo>();

    public virtual ICollection<ContProceso> ContProcesos { get; set; } = new List<ContProceso>();

    public virtual ICollection<ContTipoPoliza> ContTipoPolizas { get; set; } = new List<ContTipoPoliza>();

    public virtual ICollection<LisTipoPoliza> LisTipoPolizas { get; set; } = new List<LisTipoPoliza>();
}
