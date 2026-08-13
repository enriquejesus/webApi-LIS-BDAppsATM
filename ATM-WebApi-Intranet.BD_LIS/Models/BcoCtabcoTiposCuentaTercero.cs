using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BcoCtabcoTiposCuentaTercero
{
    public int Id { get; set; }

    public string TipoCuenta { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int? Visible { get; set; }
}
