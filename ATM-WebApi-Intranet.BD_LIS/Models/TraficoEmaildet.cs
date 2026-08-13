using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoEmaildet
{
    public int IdGrupo { get; set; }

    public int Consecutivo { get; set; }

    public int TipoGrupo { get; set; }

    public string Email { get; set; } = null!;

    public virtual TraficoEmail IdGrupoNavigation { get; set; } = null!;
}
