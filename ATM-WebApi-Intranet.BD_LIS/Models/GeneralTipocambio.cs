using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralTipocambio
{
    public DateTime IdFecha { get; set; }

    public int IdModulo { get; set; }

    public int IdBanco { get; set; }

    public int IdTipocambio { get; set; }

    public int IdTipomoneda { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? IpUser { get; set; }

    public string? IdUser { get; set; }

    public virtual TraficoBanco IdBancoNavigation { get; set; } = null!;

    public virtual GeneralTipostipocambio IdTipocambioNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipomonedaNavigation { get; set; } = null!;
}
