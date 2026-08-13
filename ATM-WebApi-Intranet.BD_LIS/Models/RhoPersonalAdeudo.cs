using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPersonalAdeudo
{
    public int IdAdeudo { get; set; }

    public int? IdArea { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public int IdPersonal { get; set; }

    public DateTime FechaSaldo { get; set; }

    public DateTime FechaAplicacion { get; set; }

    public DateTime? FechaFiniquito { get; set; }

    public string? ReferenciaAdeudo { get; set; }

    public decimal MontoAdeudo { get; set; }

    public decimal MontoPago { get; set; }

    public int? Mes { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? TipoDoc { get; set; }

    public int? IdDoc { get; set; }

    public int? IdLiquidacion { get; set; }

    public string? Periodo { get; set; }

    public int IdConcepto { get; set; }

    public int? TransferNomina { get; set; }

    public int? IdPrestamoTransfer { get; set; }

    public int IdSolPago { get; set; }

    public int? IdLayoutLiquidacion { get; set; }

    public int? IdAreaLiq { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual ICollection<RhoPersonalPago> RhoPersonalPagos { get; set; } = new List<RhoPersonalPago>();
}
