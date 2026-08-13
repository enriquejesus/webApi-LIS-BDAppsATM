using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipoevidenciaRelacion
{
    public int IdRelacion { get; set; }

    public int IdCliente { get; set; }

    public int IdTipoevidencia { get; set; }

    public string TipoCliente { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual DespTipoevidencium IdTipoevidenciaNavigation { get; set; } = null!;
}
