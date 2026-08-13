using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovReferenciaResuman
{
    public int IdPoliza { get; set; }

    public int NumRenglon { get; set; }

    public string? Referencia { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public string? Auxiliar5 { get; set; }

    public string? OrigenPoliza { get; set; }

    public string? IdReferencia { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public int? TipoMov { get; set; }

    public decimal? Cargo { get; set; }

    public decimal? Abono { get; set; }

    public int? IdArea { get; set; }

    public virtual ContMovPolizaContableDet ContMovPolizaContableDet { get; set; } = null!;
}
