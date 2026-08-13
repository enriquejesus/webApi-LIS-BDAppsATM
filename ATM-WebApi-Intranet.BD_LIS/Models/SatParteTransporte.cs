using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatParteTransporte
{
    public int IdParteTransporte { get; set; }

    public string ClavePtransporte { get; set; } = null!;

    public string DescripcionPtransporte { get; set; } = null!;

    public DateTime? FVigencia { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<MttoTiposUnidade> MttoTiposUnidades { get; set; } = new List<MttoTiposUnidade>();
}
