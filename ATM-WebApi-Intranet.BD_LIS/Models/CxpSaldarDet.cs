using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpSaldarDet
{
    public int IdCxpsaldardet { get; set; }

    public int? IdFolio { get; set; }

    public int? IdArea { get; set; }

    public int? IdRecepfactDet { get; set; }

    public decimal? SaldoDoc { get; set; }

    public decimal? MontoAplicado { get; set; }

    public virtual CxpSaldar? CxpSaldar { get; set; }
}
