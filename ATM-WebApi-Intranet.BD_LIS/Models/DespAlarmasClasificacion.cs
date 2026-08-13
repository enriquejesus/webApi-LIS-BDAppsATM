using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAlarmasClasificacion
{
    public int IdClasificacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespAlarma> DespAlarmas { get; set; } = new List<DespAlarma>();
}
