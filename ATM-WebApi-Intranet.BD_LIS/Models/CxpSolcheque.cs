using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpSolcheque
{
    public int IdSolcheque { get; set; }

    public int? IdProveedor { get; set; }

    public int IdLote { get; set; }

    public int? IdCheque { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdOrigenref { get; set; }

    public string NumSolcheque { get; set; } = null!;

    public string DescConcepto { get; set; } = null!;

    public DateTime FechaCaptura { get; set; }

    public int? IdAutoriza { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime FechaSol { get; set; }

    public int IdAreasol { get; set; }

    public int IdDeptosol { get; set; }

    public DateTime FechaIngreso { get; set; }

    public decimal MontoSol { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public string? Beneficiario { get; set; }

    public string? StatusSol { get; set; }

    public int? TipoOrigen { get; set; }

    public int TipoPago { get; set; }

    public int? IdMonedaBase { get; set; }

    public int? IdSoldirecta { get; set; }

    public string? NumRecepfact { get; set; }

    public int IdAreapago { get; set; }

    public int? IdCompania { get; set; }

    public int IdMultiEmpresa { get; set; }

    public virtual ICollection<CxpPagare> CxpPagares { get; set; } = new List<CxpPagare>();

    public virtual GeneralArea IdAreapagoNavigation { get; set; } = null!;

    public virtual Companium? IdCompaniaNavigation { get; set; }

    public virtual CxpProveedor? IdProveedorNavigation { get; set; }
}
