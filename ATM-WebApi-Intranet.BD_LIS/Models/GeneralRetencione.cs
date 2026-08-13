using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralRetencione
{
    public int IdRetencion { get; set; }

    public decimal FactorRetencion { get; set; }

    public string? Descripcion { get; set; }

    public int Ingresos { get; set; }

    public int Egresos { get; set; }

    public string? CuentaRetencion { get; set; }

    public int MttoRet { get; set; }

    public int? IdSatImpuesto { get; set; }

    public int? IdTipoFactor { get; set; }

    public int? IdConceptoCxp { get; set; }

    public bool EsResico { get; set; }

    public string? ClaveContable { get; set; }

    public string? ClaveContableContrapartida { get; set; }

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ContCtasretencione> ContCtasretenciones { get; set; } = new List<ContCtasretencione>();

    public virtual ICollection<CxpRecepfactMulticoncepto> CxpRecepfactMulticonceptos { get; set; } = new List<CxpRecepfactMulticoncepto>();

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();

    public virtual SatImpuesto? IdSatImpuestoNavigation { get; set; }

    public virtual SatTipoFactor? IdTipoFactorNavigation { get; set; }
}
