using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoPlancarreraCategoria
{
    public int IdPlanCategoria { get; set; }

    public int IdPlan { get; set; }

    public int IdCategoria { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;

    public virtual RhoPlancarrera IdPlanNavigation { get; set; } = null!;
}
