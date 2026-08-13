using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPagoContribucionesConcepto
{
    public int IdConcepto { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool Estatus { get; set; }

    public virtual ICollection<ContPagoContribucionesDet> ContPagoContribucionesDets { get; set; } = new List<ContPagoContribucionesDet>();
}
