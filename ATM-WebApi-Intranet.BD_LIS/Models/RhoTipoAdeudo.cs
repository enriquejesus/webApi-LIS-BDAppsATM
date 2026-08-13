using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoAdeudo
{
    public int IdTipoAdeudo { get; set; }

    public int? IdConcepto { get; set; }

    public string? DescAdeudo { get; set; }

    public int? IndSelEmbargo { get; set; }

    public virtual TraficoConcepto? IdConceptoNavigation { get; set; }

    public virtual ICollection<RhoCuotaExtraordinarium> RhoCuotaExtraordinaria { get; set; } = new List<RhoCuotaExtraordinarium>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoes { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoPersonalSaldo> RhoPersonalSaldos { get; set; } = new List<RhoPersonalSaldo>();

    public virtual ICollection<RhoTipoPrestamo> RhoTipoPrestamos { get; set; } = new List<RhoTipoPrestamo>();
}
