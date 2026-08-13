using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPresupuestosCentrocosto
{
    public int IdContPresupuestosCentrocosto { get; set; }

    public int IdAnio { get; set; }

    public int IdCuenta { get; set; }

    public int IdEmpresa { get; set; }

    public virtual ICollection<ContPresupuesto> ContPresupuestos { get; set; } = new List<ContPresupuesto>();

    public virtual ICollection<ContPresupuestosCentrocostoDet> ContPresupuestosCentrocostoDets { get; set; } = new List<ContPresupuestosCentrocostoDet>();

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;
}
