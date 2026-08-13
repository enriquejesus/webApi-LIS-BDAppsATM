using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcuentum
{
    public int IdConfigcuenta { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public int IdTipocont { get; set; }

    public int Tienesegm1 { get; set; }

    public string Segm1format { get; set; } = null!;

    public int Tienesegm2 { get; set; }

    public string Segm2format { get; set; } = null!;

    public int Tienesegm3 { get; set; }

    public string Segm3format { get; set; } = null!;

    public int Tienesegm4 { get; set; }

    public string Segm4format { get; set; } = null!;

    public int Tienesegm5 { get; set; }

    public string Segm5format { get; set; } = null!;

    public int Tienesegm6 { get; set; }

    public string Segm6format { get; set; } = null!;

    public string Segm1label { get; set; } = null!;

    public string Segm2label { get; set; } = null!;

    public string Segm3label { get; set; } = null!;

    public string Segm4label { get; set; } = null!;

    public string Segm5label { get; set; } = null!;

    public string Segm6label { get; set; } = null!;

    public int IdRazon { get; set; }

    public int Nivelmaximo { get; set; }

    public string Status { get; set; } = null!;

    public int EjercicioInicia { get; set; }

    public int? EjercicioTermina { get; set; }

    public int Nivelcentrocosto { get; set; }

    public string? Formatocuenta { get; set; }

    public virtual ICollection<ContCentrocosto1> ContCentrocosto1s { get; set; } = new List<ContCentrocosto1>();

    public virtual ICollection<ContCentrocostoClase> ContCentrocostoClases { get; set; } = new List<ContCentrocostoClase>();

    public virtual ICollection<ContConceptoCxP> ContConceptoCxPs { get; set; } = new List<ContConceptoCxP>();

    public virtual ICollection<ContConceptobanco> ContConceptobancos { get; set; } = new List<ContConceptobanco>();

    public virtual ICollection<ContConceptoing> ContConceptoings { get; set; } = new List<ContConceptoing>();

    public virtual ICollection<ContConceptoliq> ContConceptoliqs { get; set; } = new List<ContConceptoliq>();

    public virtual ICollection<ContConfigcontabledetAnchocol> ContConfigcontabledetAnchocols { get; set; } = new List<ContConfigcontabledetAnchocol>();

    public virtual ICollection<ContConfigcontable> ContConfigcontables { get; set; } = new List<ContConfigcontable>();

    public virtual ICollection<ContCtasbancaria> ContCtasbancaria { get; set; } = new List<ContCtasbancaria>();

    public virtual ICollection<ContCtasdefault> ContCtasdefaults { get; set; } = new List<ContCtasdefault>();

    public virtual ICollection<ContCtasiva> ContCtasivas { get; set; } = new List<ContCtasiva>();

    public virtual ICollection<ContCtasretencione> ContCtasretenciones { get; set; } = new List<ContCtasretencione>();

    public virtual ICollection<ContCuentum> ContCuenta { get; set; } = new List<ContCuentum>();

    public virtual ICollection<ContPolizaSeries> ContPolizaSeries { get; set; } = new List<ContPolizaSeries>();

    public virtual ICollection<ContPoliza> ContPolizas { get; set; } = new List<ContPoliza>();

    public virtual ICollection<ContPresupuesto> ContPresupuestos { get; set; } = new List<ContPresupuesto>();

    public virtual ICollection<ContRangoCuentum> ContRangoCuenta { get; set; } = new List<ContRangoCuentum>();

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();

    public virtual ComprasRazonSocial IdRazonNavigation { get; set; } = null!;

    public virtual ContTipoContabilidad IdTipocontNavigation { get; set; } = null!;
}
