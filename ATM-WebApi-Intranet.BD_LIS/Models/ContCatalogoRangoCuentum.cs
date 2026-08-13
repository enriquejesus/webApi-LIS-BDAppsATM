using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoRangoCuentum
{
    public int IdRangoCuenta { get; set; }

    public string? CuentaIni { get; set; }

    public string? SubctaIni { get; set; }

    public string? Aux1Ini { get; set; }

    public string? Aux2Ini { get; set; }

    public string? Aux3Ini { get; set; }

    public string? Aux4Ini { get; set; }

    public string? Aux5Ini { get; set; }

    public string? CuentaFin { get; set; }

    public string? SubctaFin { get; set; }

    public string? Aux1Fin { get; set; }

    public string? Aux2Fin { get; set; }

    public string? Aux3Fin { get; set; }

    public string? Aux4Fin { get; set; }

    public string? Aux5Fin { get; set; }

    public string? Descripcion { get; set; }

    public string? EstatusRango { get; set; }

    public int? TipoRango { get; set; }

    public int? NivelCentroCosto { get; set; }

    public int? IdGerencialIndicador { get; set; }

    public string? DescripcionDlls { get; set; }

    public virtual ICollection<ContCatalogoCuentum> ContCatalogoCuenta { get; set; } = new List<ContCatalogoCuentum>();
}
