using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRecepfact
{
    public int IdRecepfact { get; set; }

    public int IdArea { get; set; }

    public int IdProveedor { get; set; }

    public string NumRecepfact { get; set; } = null!;

    public DateTime FechaRecepfact { get; set; }

    public decimal MontoIva { get; set; }

    public string? Observaciones { get; set; }

    public decimal MontoRecepfact { get; set; }

    public decimal MontoPago { get; set; }

    public decimal MontoNcredito { get; set; }

    public DateTime? FechaPago { get; set; }

    public decimal MontoIvancredito { get; set; }

    public decimal MontoNcargo { get; set; }

    public decimal MontoIvancargo { get; set; }

    public string? StatusRecepfact { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public decimal? MontoRetencion { get; set; }

    public decimal FactorRetencionResico { get; set; }

    public int IdMultiEmpresa { get; set; }

    public decimal? FactorImpuestoCedular { get; set; }

    public virtual ICollection<CxpRecepfactDet> CxpRecepfactDets { get; set; } = new List<CxpRecepfactDet>();

    public virtual ICollection<CxpRegistroEvalProveedor> CxpRegistroEvalProveedors { get; set; } = new List<CxpRegistroEvalProveedor>();

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
