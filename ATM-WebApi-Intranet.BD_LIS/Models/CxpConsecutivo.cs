using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpConsecutivo
{
    public int ConsecProv { get; set; }

    public int ConsecRecepfact { get; set; }

    public int ConsecRecepfactdet { get; set; }

    public int ConsecProvcxp { get; set; }

    public int? ConsecSolcheque { get; set; }

    public int? ConsecAnticipo { get; set; }

    public int ConsecPagare { get; set; }
}
