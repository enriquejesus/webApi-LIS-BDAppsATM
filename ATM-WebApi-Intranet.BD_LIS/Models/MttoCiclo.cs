using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoCiclo
{
    public string IdCiclo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int? Tope { get; set; }

    public string? TipoMtto { get; set; }

    public string? TipoMedida { get; set; }

    public int TipoCiclo { get; set; }

    public virtual ICollection<MttoCicloServicio> MttoCicloServicios { get; set; } = new List<MttoCicloServicio>();

    public virtual ICollection<MttoRelacionCiclo> MttoRelacionCicloIdCicloDepNavigations { get; set; } = new List<MttoRelacionCiclo>();

    public virtual ICollection<MttoRelacionCiclo> MttoRelacionCicloIdCicloNavigations { get; set; } = new List<MttoRelacionCiclo>();

    public virtual ICollection<MttoUnidadCiclo> MttoUnidadCiclos { get; set; } = new List<MttoUnidadCiclo>();
}
