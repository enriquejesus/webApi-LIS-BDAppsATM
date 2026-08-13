using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentactapago
{
    public int IdRentactapago { get; set; }

    public int IdTercero { get; set; }

    public int IdArea { get; set; }

    public string NumRentactapago { get; set; } = null!;

    public decimal MontoRenta { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoOtros { get; set; }

    public decimal MontoIvaotros { get; set; }

    public decimal MontoRetencionotros { get; set; }

    public string? FacturaTercero { get; set; }

    public string StatusRentactapago { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int IdTipoMoneda { get; set; }

    public int? IdRecepfact { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int TipoRenctapago { get; set; }

    public int? IdCtapagofin { get; set; }

    public string? NumInciso { get; set; }

    public int IdAreafacturacion { get; set; }

    public virtual ICollection<TercerosRentactapagoRenlect> TercerosRentactapagoRenlects { get; set; } = new List<TercerosRentactapagoRenlect>();

    public virtual ICollection<TercerosRentactapagoRenotro> TercerosRentactapagoRenotros { get; set; } = new List<TercerosRentactapagoRenotro>();

    public virtual ICollection<TercerosRentadoc> TercerosRentadocs { get; set; } = new List<TercerosRentadoc>();
}
