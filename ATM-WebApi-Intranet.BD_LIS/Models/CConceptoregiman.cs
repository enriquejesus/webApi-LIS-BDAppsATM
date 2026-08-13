using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CConceptoregiman
{
    public int IdConceptoregimen { get; set; }

    public string Descripcion { get; set; } = null!;

    public int Clasificacion { get; set; }

    public int IdRegimen { get; set; }

    public virtual ICollection<CAcuseRecibo> CAcuseRecibos { get; set; } = new List<CAcuseRecibo>();

    public virtual ICollection<CReposicionDoc> CReposicionDocs { get; set; } = new List<CReposicionDoc>();
}
