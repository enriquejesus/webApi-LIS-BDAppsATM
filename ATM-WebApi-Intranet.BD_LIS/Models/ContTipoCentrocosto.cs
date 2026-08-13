using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContTipoCentrocosto
{
    public int IdTipoCentrocosto { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ContCentrocosto1> ContCentrocosto1s { get; set; } = new List<ContCentrocosto1>();

    public virtual ICollection<ContCentrocostoClase> ContCentrocostoClases { get; set; } = new List<ContCentrocostoClase>();

    public virtual ICollection<ContCuentaEmpresa> ContCuentaEmpresas { get; set; } = new List<ContCuentaEmpresa>();

    public virtual ICollection<ContCuentaEmpresasCentrocosto> ContCuentaEmpresasCentrocostos { get; set; } = new List<ContCuentaEmpresasCentrocosto>();
}
