using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioActContableDet
{
    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public int IdRenglon { get; set; }

    public string? Descripcion { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public int? TipoMovimiento { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public string? Contabiliza { get; set; }

    public int? CCuenta { get; set; }

    public string? ClaveContable { get; set; }

    public int? NivelDetalle { get; set; }

    public virtual InventarioActividadContable InventarioActividadContable { get; set; } = null!;
}
