using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPersonalSaldo
{
    public int IdSaldo { get; set; }

    public int IdPersonal { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public decimal? MontoSaldo { get; set; }

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoTipoAdeudo? IdTipoAdeudoNavigation { get; set; }
}
