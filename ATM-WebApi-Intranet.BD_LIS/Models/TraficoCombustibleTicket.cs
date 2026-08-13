using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombustibleTicket
{
    public int IdArea { get; set; }

    public int IdTicket { get; set; }

    public string NoTicket { get; set; } = null!;

    public int IdCombustible { get; set; }

    public string NoConsecutivo { get; set; } = null!;

    public int IdProveedor { get; set; }

    public int NoViaje { get; set; }

    public DateTime FechaVale { get; set; }

    public decimal CantidadLts { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Ieps { get; set; }

    public decimal Importe { get; set; }

    public string NoFactura { get; set; } = null!;

    public string TipoComb { get; set; } = null!;

    public int TipoCarga { get; set; }

    public decimal FactorIva { get; set; }

    public decimal FactorIeps { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int? IdConciliacion { get; set; }

    public virtual ValesConciliacion? IdConciliacionNavigation { get; set; }
}
