using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalPuentesCasetum
{
    public int IdConsecutivo { get; set; }

    public int IdPuente { get; set; }

    public int NoEjes { get; set; }

    public int IdConcepto { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTarifa { get; set; }

    public string TipoServ { get; set; } = null!;

    public int IdTipoUnidad { get; set; }

    public virtual TraficoFactOtro IdConceptoNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;
}
