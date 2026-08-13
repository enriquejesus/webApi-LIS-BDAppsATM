using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFacturaIave
{
    public int IdFactura { get; set; }

    public string? Factura { get; set; }

    public string? Archivo { get; set; }

    public string? Periodo { get; set; }

    public int? IdProveedor { get; set; }

    public DateTime? FechaFactura { get; set; }

    public decimal? MontoImporte { get; set; }

    public decimal? MontoFacturado { get; set; }

    public decimal? MontoCargo { get; set; }

    public decimal? MontoAbono { get; set; }

    public string? EstatusFact { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public string? Observaciones { get; set; }

    public int IdIva { get; set; }

    public decimal? MontoIva { get; set; }

    public decimal AbonoAdicional { get; set; }

    public decimal CargoAdicional { get; set; }

    public decimal OtrosCargos { get; set; }

    public decimal OtrosDescuentos { get; set; }

    public int? IdRecepfact { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdRelacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdSegmentacion { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual TraficoProveedorCasetum? IdProveedorNavigation { get; set; }

    public virtual TraficoArchivoCasetasSegmentado IdSegmentacionNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoFacturaIaveRelacion> TraficoFacturaIaveRelacions { get; set; } = new List<TraficoFacturaIaveRelacion>();
}
