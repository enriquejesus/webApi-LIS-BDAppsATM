using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTransVelocidadDelantera
{
    public int IdTransVelocidadDelantera { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<MttoEspecializacionUnidad> MttoEspecializacionUnidads { get; set; } = new List<MttoEspecializacionUnidad>();
}
