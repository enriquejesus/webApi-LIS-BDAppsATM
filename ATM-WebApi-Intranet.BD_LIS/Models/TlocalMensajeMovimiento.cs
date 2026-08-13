using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalMensajeMovimiento
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int IdMensaje { get; set; }

    public int IdMovimiento { get; set; }

    public virtual DespMensaje DespMensaje { get; set; } = null!;

    public virtual TlocalMovimiento IdMovimientoNavigation { get; set; } = null!;
}
