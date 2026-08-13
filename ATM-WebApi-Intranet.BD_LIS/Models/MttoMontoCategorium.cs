using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoMontoCategorium
{
    public int Id { get; set; }

    public int IdCategoria { get; set; }

    public decimal? Monto { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;
}
