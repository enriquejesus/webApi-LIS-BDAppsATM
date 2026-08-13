using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMarcasRenovado
{
    public string IdMarcaRenovado { get; set; } = null!;

    public string NombreMarcaRenovado { get; set; } = null!;

    public virtual ICollection<LlantasModelosRenovado> LlantasModelosRenovados { get; set; } = new List<LlantasModelosRenovado>();
}
