using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEdoCtaProveedor
{
    public int IdRecepfactdet { get; set; }

    public int IdArea { get; set; }

    public int? IdProveedor { get; set; }

    public string NumProveedor { get; set; } = null!;

    public string NombreProveedor { get; set; } = null!;

    public DateTime? FechaDoc { get; set; }

    public string? Folio { get; set; }

    public int IdTipoDoc { get; set; }

    public string? NumFactura { get; set; }

    public string NumRecepfact { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string DocRelacionado { get; set; } = null!;

    public decimal? Cargo { get; set; }

    public decimal? Abono { get; set; }

    public string? Uuid { get; set; }

    public int? IdTipoMoneda { get; set; }

    public string LeyendaMoneda { get; set; } = null!;

    public decimal? MontoTipoCambio { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int IdRecepfactdetFact { get; set; }

    public decimal? SaldoDoc { get; set; }

    public string? Referencia { get; set; }

    public DateTime? FechaVence { get; set; }
}
