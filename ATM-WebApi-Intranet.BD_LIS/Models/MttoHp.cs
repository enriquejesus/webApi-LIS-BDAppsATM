using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoHp
{
    public int IdHp { get; set; }

    public string Clave { get; set; } = null!;

    public decimal RangoInferior { get; set; }

    public decimal RangoSuperior { get; set; }

    public virtual ICollection<MttoEspecializacionUnidad> MttoEspecializacionUnidads { get; set; } = new List<MttoEspecializacionUnidad>();
}
