using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpPagare
{
    public int IdPagare { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int IdRecepfact { get; set; }

    public string NumPagare { get; set; } = null!;

    public int Renglon { get; set; }

    public DateTime FechaPagare { get; set; }

    public string? StatusPagare { get; set; }

    public decimal MontoPagare { get; set; }

    public DateTime? FechaDescto { get; set; }

    public decimal MontoPago { get; set; }

    public decimal MontoDescto { get; set; }

    public DateTime? FechaPago { get; set; }

    public int? IdSolcheque { get; set; }

    public int? IdLote { get; set; }

    public DateTime? FechaSol { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdMonedaBase { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public DateTime? FechaContabilizadoDescto { get; set; }

    public string? NoPolizaDescto { get; set; }

    public string? ObservacionesPago { get; set; }

    public int? FormaDePago { get; set; }

    public int? IdCaja { get; set; }

    public int? NumReposicion { get; set; }

    public int? IdReposicion { get; set; }

    public virtual CxpRecepfactDet? IdRecepfactdetNavigation { get; set; }

    public virtual CxpSolcheque? IdSolchequeNavigation { get; set; }
}
