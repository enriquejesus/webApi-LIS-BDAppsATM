using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentaEmpresa
{
    public int IdRenglon { get; set; }

    public int IdCuenta { get; set; }

    public int IdEmpresa { get; set; }

    public string EstatusCuenta { get; set; } = null!;

    public DateTime FechaActivacion { get; set; }

    public DateTime? FechaInactivacion { get; set; }

    public int TipoCentroCosto { get; set; }

    public int IdCentrocostoClase { get; set; }

    public int IdSucursal { get; set; }

    public virtual ContCentrocostoClase IdCentrocostoClaseNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual ContSucursal IdSucursalNavigation { get; set; } = null!;

    public virtual ContTipoCentrocosto TipoCentroCostoNavigation { get; set; } = null!;
}
