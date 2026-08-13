using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VSaldosProveedor
{
    public int IdModulo { get; set; }

    public int IdDoc { get; set; }

    public string? TipoDocumento { get; set; }

    public int? IdProveedor { get; set; }

    public string Proveedor { get; set; } = null!;

    public DateTime? FechaDoc { get; set; }

    public string? NumFactura { get; set; }

    public string NumRecepfact { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? DocRelacionado { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Retencion { get; set; }

    public decimal? Total { get; set; }

    public decimal? TotalParaSaldo { get; set; }

    public string Uuid { get; set; } = null!;

    public string LeyendaMoneda { get; set; } = null!;

    public decimal? MontoTipoCambio { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string Area { get; set; } = null!;

    public int IdRecepfactdet { get; set; }

    public int IdAnticipo { get; set; }

    public decimal? IdTipoMoneda { get; set; }

    public decimal? SaldoDoc { get; set; }
}
