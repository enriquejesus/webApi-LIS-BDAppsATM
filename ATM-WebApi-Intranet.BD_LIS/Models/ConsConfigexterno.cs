using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsConfigexterno
{
    public int IdConfigexterno { get; set; }

    public string? CveRemitente { get; set; }

    public string? CveDestinatario { get; set; }

    public string CveCliente { get; set; } = null!;

    public int? IdTercero { get; set; }

    public int? TipoServicio { get; set; }

    public int? IdSucursaldestino { get; set; }

    public int? IdSucursalorigen { get; set; }
}
