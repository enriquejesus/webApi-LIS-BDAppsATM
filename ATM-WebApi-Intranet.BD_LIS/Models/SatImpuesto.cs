using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatImpuesto
{
    public int IdImpuesto { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<GeneralIva> GeneralIvas { get; set; } = new List<GeneralIva>();

    public virtual ICollection<GeneralRetencione> GeneralRetenciones { get; set; } = new List<GeneralRetencione>();

    public virtual ICollection<SatTasaCuotum> SatTasaCuota { get; set; } = new List<SatTasaCuotum>();
}
