using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressUnidadDetalleInsumo
{
    public int IdMttoExpressUnidadDetalleInsumo { get; set; }

    public int IdMttoExpressUnidadDetalle { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public int Consignacion { get; set; }

    public int Cantidad { get; set; }

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual MttoExpressUnidadDetalle IdMttoExpressUnidadDetalleNavigation { get; set; } = null!;
}
