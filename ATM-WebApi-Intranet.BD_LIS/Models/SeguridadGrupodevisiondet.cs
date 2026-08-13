using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadGrupodevisiondet
{
    public int IdGrupodevision { get; set; }

    public int IdArea { get; set; }

    public virtual BancoGrupodevisiondet? BancoGrupodevisiondet { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadGrupodevision IdGrupodevisionNavigation { get; set; } = null!;
}
