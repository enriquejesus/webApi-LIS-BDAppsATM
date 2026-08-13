using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoSolicitudPagoDet
{
    public int IdSolicitud { get; set; }

    public int Consecutivo { get; set; }

    public int IdConcepto { get; set; }

    public decimal MontoConcepto { get; set; }

    public string DescConcepto { get; set; } = null!;

    public int NaturalezaConcepto { get; set; }

    public int CantidadLiq { get; set; }

    public decimal MontoAdeudo { get; set; }

    public decimal MontoPago { get; set; }

    public int TipoAdeudo { get; set; }

    public int TipoDoc { get; set; }

    public int RefDoc { get; set; }

    public DateTime? FechaConcepto { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Exento { get; set; }

    public virtual RhoSolicitudPagoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual RhoSolicitudPago IdSolicitudNavigation { get; set; } = null!;
}
