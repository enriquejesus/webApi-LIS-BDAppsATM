using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespLecturapatio
{
    public int IdLectpatio { get; set; }

    public int IdEstacion { get; set; }

    public string NumLectpatio { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int EdoDoc { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public int IdVigilante { get; set; }

    public string IdUsuario { get; set; } = null!;

    public virtual ICollection<DespLecturapatiodet> DespLecturapatiodets { get; set; } = new List<DespLecturapatiodet>();
}
