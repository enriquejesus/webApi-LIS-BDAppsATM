using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespStatusviaje
{
    public int IdStatusviaje { get; set; }

    public string NombreStatusViaje { get; set; } = null!;

    public virtual ICollection<DespBitacorastatusviaje> DespBitacorastatusviajes { get; set; } = new List<DespBitacorastatusviaje>();

    public virtual ICollection<DespTiposegdet> DespTiposegdets { get; set; } = new List<DespTiposegdet>();
}
