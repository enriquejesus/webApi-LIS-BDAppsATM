using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGpoautorizadet
{
    public int IdGpoautoriza { get; set; }

    public int IdAutoriza { get; set; }

    public int? Orden { get; set; }

    public int? Prioridad { get; set; }

    public virtual ComprasGpoautoriza IdGpoautorizaNavigation { get; set; } = null!;
}
