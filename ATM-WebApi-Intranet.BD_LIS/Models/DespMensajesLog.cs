using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMensajesLog
{
    public int Consecutivo { get; set; }

    public DateTime? FechaMensaje { get; set; }

    public string? Descripcion { get; set; }
}
