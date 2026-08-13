using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentaTipoimpuesto
{
    public int TipoImpuesto { get; set; }

    public int Tipocolumna { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public string Descripcion { get; set; } = null!;
}
