using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public string NumFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public decimal Total { get; set; }

    public int IdStatusFactura { get; set; }

    public int IdStatusSeg { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaModifico { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public int IdSerie { get; set; }

    public int IdAreacobranza { get; set; }

    public int IdCliente { get; set; }

    public int IdAreaelaboracion { get; set; }

    public int Tipofactura { get; set; }

    public virtual ConsFactura? ConsFactura { get; set; }

    public virtual ICollection<FacturaSeguimiento> FacturaSeguimientos { get; set; } = new List<FacturaSeguimiento>();

    public virtual GeneralArea IdAreacobranzaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaelaboracionNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual TraficoSerieGuium IdSerieNavigation { get; set; } = null!;

    public virtual FacturaStatus IdStatusFacturaNavigation { get; set; } = null!;

    public virtual FacturaStatusseguimiento IdStatusSegNavigation { get; set; } = null!;

    public virtual FacturaTipo TipofacturaNavigation { get; set; } = null!;
}
