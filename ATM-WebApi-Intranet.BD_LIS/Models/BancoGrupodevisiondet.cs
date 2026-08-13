using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoGrupodevisiondet
{
    public int IdGrupodevision { get; set; }

    public int IdArea { get; set; }

    public string AccesoTotal { get; set; } = null!;

    public string AccesoConsulta { get; set; } = null!;

    public virtual SeguridadGrupodevisiondet SeguridadGrupodevisiondet { get; set; } = null!;
}
