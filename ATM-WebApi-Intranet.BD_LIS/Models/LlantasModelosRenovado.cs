using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasModelosRenovado
{
    public int IdModeloRenovado { get; set; }

    public string IdMarcaRenovado { get; set; } = null!;

    public string DescModeloRenovado { get; set; } = null!;

    public virtual LlantasMarcasRenovado IdMarcaRenovadoNavigation { get; set; } = null!;

    public virtual ICollection<LlantasMedidasRenovado> LlantasMedidasRenovados { get; set; } = new List<LlantasMedidasRenovado>();
}
