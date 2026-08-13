using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontabledet
{
    public int IdConfigcontabledet { get; set; }

    public string? Descripcion { get; set; }

    public string? Contabiliza { get; set; }

    public int? TipoMovimiento { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public int? CCuenta { get; set; }

    public string? ClaveContable { get; set; }

    public string? ValorCveContable { get; set; }

    public int? OrdenContabilizado { get; set; }

    public string Segmento1 { get; set; } = null!;

    public string Segmento2 { get; set; } = null!;

    public string Segmento3 { get; set; } = null!;

    public string Segmento4 { get; set; } = null!;

    public string Segmento5 { get; set; } = null!;

    public string Segmento6 { get; set; } = null!;

    public int IdConfigcontable { get; set; }

    public string CampoCentrocosto { get; set; } = null!;

    public string? AfectarA { get; set; }

    public int? IdEmpresa { get; set; }

    public virtual ContConfigcontable IdConfigcontableNavigation { get; set; } = null!;
}
