using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentadoc
{
    public int IdRentadoc { get; set; }

    public int? IdRentactapago { get; set; }

    public int? IdRentacontrato { get; set; }

    public int IdArea { get; set; }

    public string? NumRentacontrato { get; set; }

    public int? IdTercero { get; set; }

    public string NumRentadoc { get; set; } = null!;

    public DateTime FInicio { get; set; }

    public DateTime FFinestimado { get; set; }

    public DateTime? FFinreal { get; set; }

    public int IdLinea { get; set; }

    public string NumLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string StatusDoc { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int IdAreafacturacion { get; set; }

    public int Tipo { get; set; }

    public string NumInciso { get; set; } = null!;

    public virtual TercerosRentacontrato? IdRentacontratoNavigation { get; set; }

    public virtual TercerosRentactapago? IdRentactapagoNavigation { get; set; }

    public virtual TercerosTercero? IdTerceroNavigation { get; set; }

    public virtual ICollection<TercerosRentactapagoRenotro> TercerosRentactapagoRenotros { get; set; } = new List<TercerosRentactapagoRenotro>();

    public virtual ICollection<TercerosRentadocRenglon> TercerosRentadocRenglons { get; set; } = new List<TercerosRentadocRenglon>();
}
