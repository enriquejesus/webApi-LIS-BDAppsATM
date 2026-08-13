using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalInterfaceSlam
{
    public int NoViajeReferencia { get; set; }

    public int IdCliente { get; set; }

    public string IdLineaRemolque { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public string Referencia { get; set; } = null!;

    public string? Observaciones { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int IdAgentead { get; set; }

    public int IdEmpresa { get; set; }

    public int Exportado { get; set; }
}
