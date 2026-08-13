using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalDemorasCpto
{
    public int Consecutivo { get; set; }

    public int IdCliente { get; set; }

    public int IdOtro { get; set; }

    public decimal MontoOtro { get; set; }

    public int IdConcepto { get; set; }

    public decimal MontoConcepto { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdTipoUnidad { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;
}
