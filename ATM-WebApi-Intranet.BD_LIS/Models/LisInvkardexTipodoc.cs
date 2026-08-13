using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisInvkardexTipodoc
{
    public string TipoDoc { get; set; } = null!;

    public string DescripcionDoc { get; set; } = null!;

    public string? DescripcionProceso { get; set; }

    public short Signo { get; set; }

    public bool IndContabiliza { get; set; }

    public bool IndConsumoInmediato { get; set; }

    public bool IndConsignacion { get; set; }

    public bool IndCalculaExistencia { get; set; }

    public bool IndCalculaPromedio { get; set; }
}
