using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoChequeDetalleCentrocosto
{
    public int IdBancoChequeDetalleCentrocosto { get; set; }

    public int IdCheque { get; set; }

    public int IdConsecutivo { get; set; }

    public string Centrocosto { get; set; } = null!;

    public int IdCentrocosto { get; set; }

    public int ConsecutivoCc { get; set; }

    public virtual BancoChequeDetalle BancoChequeDetalle { get; set; } = null!;
}
