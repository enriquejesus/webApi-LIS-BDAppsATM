using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressDetalleInsumo
{
    public int IdMttoExpressDetalleInsumo { get; set; }

    public int IdMttoExpressDetalle { get; set; }

    public string IdInsumo { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual MttoExpressDetalle IdMttoExpressDetalleNavigation { get; set; } = null!;
}
