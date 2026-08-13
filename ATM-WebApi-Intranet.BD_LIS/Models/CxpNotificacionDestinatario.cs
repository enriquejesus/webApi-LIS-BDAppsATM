using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpNotificacionDestinatario
{
    public int IdRegistro { get; set; }

    public int IdNotificacion { get; set; }

    public int IdProveedor { get; set; }

    public virtual CxpNotificacion IdNotificacionNavigation { get; set; } = null!;

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
