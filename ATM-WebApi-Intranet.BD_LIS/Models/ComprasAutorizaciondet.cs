using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasAutorizaciondet
{
    public int IdArea { get; set; }

    public int NoFirma { get; set; }

    public int IdGpoautoriza { get; set; }

    public int? Orden { get; set; }

    public int? Prioridad { get; set; }

    public virtual ComprasAutorizacion ComprasAutorizacion { get; set; } = null!;

    public virtual ComprasGpoautoriza IdGpoautorizaNavigation { get; set; } = null!;
}
