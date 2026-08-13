using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoPagosAddendum
{
    public int IdMovAddenda { get; set; }

    public int IdMovimiento { get; set; }

    public int Consecutivo { get; set; }

    public string? Descripcion { get; set; }

    public string? Valor { get; set; }

    public int Requerido { get; set; }

    public virtual TraficoMovimiento IdMovimientoNavigation { get; set; } = null!;
}
