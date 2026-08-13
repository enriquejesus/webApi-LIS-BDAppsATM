using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCierreDet
{
    public int IdCierre { get; set; }

    public int Consecutivo { get; set; }

    public string IdModulo { get; set; } = null!;

    public int? StatusCierre { get; set; }

    public virtual ICollection<ContCierreDetD> ContCierreDetDs { get; set; } = new List<ContCierreDetD>();

    public virtual ContCierre IdCierreNavigation { get; set; } = null!;
}
