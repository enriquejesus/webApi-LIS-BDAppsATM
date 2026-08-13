using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTipoTran
{
    public int IdTipoTrans { get; set; }

    public int Clave { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<MttoEspecializacionUnidad> MttoEspecializacionUnidads { get; set; } = new List<MttoEspecializacionUnidad>();
}
