using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPagoContribucionesPeriodicidad
{
    public int IdPeriodicidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool Estatus { get; set; }

    public virtual ICollection<ContPagoContribucione> ContPagoContribuciones { get; set; } = new List<ContPagoContribucione>();
}
