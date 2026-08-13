using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvenioMvto
{
    public int IdCliente { get; set; }

    public int IdConvenio { get; set; }

    public int Consecutivo { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdRuta { get; set; }
}
