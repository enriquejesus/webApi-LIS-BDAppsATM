using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContActividadContableDet
{
    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public int IdModulo { get; set; }

    public int IdRenglon { get; set; }

    public string? Descripcion { get; set; }

    public string? Contabiliza { get; set; }

    public string? Area { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public string? Auxiliar5 { get; set; }

    public int? TipoMovimiento { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public int? CCuenta { get; set; }

    public string? ClaveContable { get; set; }

    public string? ValorCveContable { get; set; }

    public int? OrdenContabilizado { get; set; }

    public virtual ContActividadContable ContActividadContable { get; set; } = null!;
}
