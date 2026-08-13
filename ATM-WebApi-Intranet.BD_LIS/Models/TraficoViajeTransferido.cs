using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViajeTransferido
{
    public int IdAreaOrigen { get; set; }

    public int NoViajeOrigen { get; set; }

    public int IdAreaDestino { get; set; }

    public int NoViajeDestino { get; set; }

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
