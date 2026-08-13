using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpress
{
    public int IdMttoExpress { get; set; }

    public int Folio { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual ICollection<MttoExpressDetalle> MttoExpressDetalles { get; set; } = new List<MttoExpressDetalle>();

    public virtual ICollection<MttoExpressUnidad> MttoExpressUnidads { get; set; } = new List<MttoExpressUnidad>();

    public virtual ICollection<MttoTiposUnidade> MttoTiposUnidades { get; set; } = new List<MttoTiposUnidade>();
}
