using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BanderaDetalle
{
    public int IdBanderaColor { get; set; }

    public int IdBandera { get; set; }

    public string De { get; set; } = null!;

    public string A { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual Bandera IdBanderaNavigation { get; set; } = null!;
}
