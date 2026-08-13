using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasProvcium
{
    public int IdRazon { get; set; }

    public int IdProveedor { get; set; }

    public int? Idcta1 { get; set; }

    public int? Idcta2 { get; set; }

    public int? Idcta3 { get; set; }

    public int? Idcta4 { get; set; }

    public int? Idcta5 { get; set; }

    public int? Idcta6 { get; set; }

    public virtual ComprasProveedor IdProveedorNavigation { get; set; } = null!;
}
