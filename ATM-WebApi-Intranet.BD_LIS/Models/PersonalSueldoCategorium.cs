using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalSueldoCategorium
{
    public int? IdCategoria { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public decimal? SalarioBase { get; set; }

    public decimal? SalarioBaseConvenido { get; set; }

    public virtual PersonalCatalogoCategorium? IdCategoriaNavigation { get; set; }

    public virtual Empresa? IdMultiEmpresaNavigation { get; set; }
}
