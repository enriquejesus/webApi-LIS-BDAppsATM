using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalParametro
{
    public int IdArea { get; set; }

    public int NumMovimientoMax { get; set; }

    public string NumMovimientoAlpha { get; set; } = null!;

    public string NumMovimientoFormat { get; set; } = null!;

    public int NumSolicitudMax { get; set; }

    public string NumSolicitudAlpha { get; set; } = null!;

    public string NumSolicitudFormat { get; set; } = null!;

    public int NumEntregaMax { get; set; }

    public string NumEntregaAlpha { get; set; } = null!;

    public string NumEntregaFormat { get; set; } = null!;

    public int NumNominaMax { get; set; }

    public string NumNominaAlpha { get; set; } = null!;

    public string NumNominaFormat { get; set; } = null!;

    public int NumGastoMax { get; set; }

    public string NumGastoAlpha { get; set; } = null!;

    public string NumGastoFormat { get; set; } = null!;

    public int NumTransfMax { get; set; }

    public string NumTransfAlpha { get; set; } = null!;

    public string NumTransfFormat { get; set; } = null!;

    public int NumEmbarqueMax { get; set; }

    public string NumEmbarqueAlpha { get; set; } = null!;

    public string NumEmbarqueFormat { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;
}
