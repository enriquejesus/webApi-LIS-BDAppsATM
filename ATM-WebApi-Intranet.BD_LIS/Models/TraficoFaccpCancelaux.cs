using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFaccpCancelaux
{
    public int IdFaccpcancel { get; set; }

    public string NumFactura { get; set; } = null!;

    public string NumCp { get; set; } = null!;

    public DateTime? FechaCancel { get; set; }
}
