using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoFrecuente
{
    public int IdFolio { get; set; }

    public int IdArea { get; set; }

    public string Nombre { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime Fecha { get; set; }

    public int Estado { get; set; }

    public virtual ICollection<MttoFrecuentedet> MttoFrecuentedets { get; set; } = new List<MttoFrecuentedet>();
}
