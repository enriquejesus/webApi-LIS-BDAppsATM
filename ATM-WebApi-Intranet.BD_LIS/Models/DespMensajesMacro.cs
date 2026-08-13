using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMensajesMacro
{
    public int IdArea { get; set; }

    public int IdMensaje { get; set; }

    public int IdCampo { get; set; }

    public string? Valor { get; set; }
}
