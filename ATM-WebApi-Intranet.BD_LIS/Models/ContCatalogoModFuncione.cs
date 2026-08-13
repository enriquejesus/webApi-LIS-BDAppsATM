using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoModFuncione
{
    public int IdFuncion { get; set; }

    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public int? IdTipoPoliza { get; set; }

    public virtual ContCatalogoTipoPoliza? IdTipoPolizaNavigation { get; set; }
}
