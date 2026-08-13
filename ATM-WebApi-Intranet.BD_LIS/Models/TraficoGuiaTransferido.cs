using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaTransferido
{
    public int IdAreaOrigen { get; set; }

    public int NoGuiaOrigen { get; set; }

    public int IdAreaDestino { get; set; }

    public int NoGuiaDestino { get; set; }
}
