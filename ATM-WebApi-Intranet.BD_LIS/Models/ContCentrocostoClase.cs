using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCentrocostoClase
{
    public int IdCentrocostoClase { get; set; }

    public int TipoCentrocosto { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdConfigcuenta { get; set; }

    public virtual ICollection<ContCentrocosto1> ContCentrocosto1s { get; set; } = new List<ContCentrocosto1>();

    public virtual ICollection<ContCuentum> ContCuenta { get; set; } = new List<ContCuentum>();

    public virtual ICollection<ContCuentaEmpresa> ContCuentaEmpresas { get; set; } = new List<ContCuentaEmpresa>();

    public virtual ICollection<ContCuentaEmpresasCentrocosto> ContCuentaEmpresasCentrocostos { get; set; } = new List<ContCuentaEmpresasCentrocosto>();

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContTipoCentrocosto TipoCentrocostoNavigation { get; set; } = null!;
}
