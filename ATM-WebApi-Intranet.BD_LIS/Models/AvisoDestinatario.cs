using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AvisoDestinatario
{
    public int IdAviso { get; set; }

    public int IdUsuario { get; set; }

    public string Estatus { get; set; } = null!;
}
