using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatUsoCfdi
{
    public int IdUsoCfdi { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool PFisica { get; set; }

    public bool PMoral { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();
}
