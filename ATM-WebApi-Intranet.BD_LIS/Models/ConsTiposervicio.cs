using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTiposervicio
{
    public int IdTiposervicio { get; set; }

    public string Tiposervicio { get; set; } = null!;

    public virtual ICollection<ConsSolicitud> ConsSolicituds { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsTrayecto> ConsTrayectos { get; set; } = new List<ConsTrayecto>();
}
