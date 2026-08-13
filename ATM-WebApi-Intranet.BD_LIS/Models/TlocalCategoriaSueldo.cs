using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalCategoriaSueldo
{
    public int IdTipoSueldo { get; set; }

    public int IdCategoria { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;

    public virtual TlocalSueldo IdTipoSueldoNavigation { get; set; } = null!;
}
