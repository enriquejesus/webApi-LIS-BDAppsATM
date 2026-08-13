using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatoElectronicoRelacionCliente
{
    public int IdFormato { get; set; }

    public int Consecutivo { get; set; }

    public int IdCliente { get; set; }

    public int Documento { get; set; }

    public virtual FormatoElectronico FormatoElectronico { get; set; } = null!;
}
