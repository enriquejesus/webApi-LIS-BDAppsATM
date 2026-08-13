using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRelacionCiclo
{
    public int Id { get; set; }

    public string? IdCiclo { get; set; }

    public string? IdCicloDep { get; set; }

    public virtual MttoCiclo? IdCicloDepNavigation { get; set; }

    public virtual MttoCiclo? IdCicloNavigation { get; set; }
}
