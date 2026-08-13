using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentacontrato
{
    public int IdRentacontrato { get; set; }

    public int? IdTercero { get; set; }

    public string NumRentacontrato { get; set; } = null!;

    public DateTime? FInicio { get; set; }

    public DateTime FFinestimado { get; set; }

    public DateTime? FFinreal { get; set; }

    public string? Observaciones { get; set; }

    public string StatusContrato { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int? IdAreafacturacion { get; set; }

    public int TipoFacturacion { get; set; }

    public virtual TercerosTercero? IdTerceroNavigation { get; set; }

    public virtual ICollection<TercerosRentacontratoRenglon> TercerosRentacontratoRenglons { get; set; } = new List<TercerosRentacontratoRenglon>();

    public virtual ICollection<TercerosRentadoc> TercerosRentadocs { get; set; } = new List<TercerosRentadoc>();

    public virtual ICollection<TercerosRentasig> TercerosRentasigs { get; set; } = new List<TercerosRentasig>();
}
