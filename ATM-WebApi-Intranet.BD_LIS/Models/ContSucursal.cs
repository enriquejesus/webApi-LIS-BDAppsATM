using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContSucursal
{
    public int IdSucursal { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdEmpresa { get; set; }

    public virtual ICollection<ContCuentum> ContCuenta { get; set; } = new List<ContCuentum>();

    public virtual ICollection<ContCuentaEmpresa> ContCuentaEmpresas { get; set; } = new List<ContCuentaEmpresa>();

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;
}
