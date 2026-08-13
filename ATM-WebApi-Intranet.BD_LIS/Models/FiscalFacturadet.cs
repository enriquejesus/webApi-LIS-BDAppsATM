using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalFacturadet
{
    public int IdRecepfact { get; set; }

    public int Factura { get; set; }

    public int FacturaConsecutivo { get; set; }

    public int? IdTipoperacion { get; set; }

    public decimal? FactorDeducible { get; set; }

    public decimal? Monto { get; set; }

    public int? TipoMonto { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? Afectacion { get; set; }

    public int? Ietu { get; set; }

    public string? FacturaIave { get; set; }

    public int? IdClasificacion { get; set; }
}
