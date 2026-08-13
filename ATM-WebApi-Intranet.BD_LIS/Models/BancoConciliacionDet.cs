using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoConciliacionDet
{
    public int IdConciliacion { get; set; }

    public int Renglon { get; set; }

    public int? TipoOrigen { get; set; }

    public int? IdOrigen { get; set; }

    public int? Conciliado { get; set; }

    public virtual BancoConciliacion IdConciliacionNavigation { get; set; } = null!;
}
