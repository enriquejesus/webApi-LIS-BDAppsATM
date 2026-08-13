using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMedidasRenovado
{
    public int IdModeloRenovado { get; set; }

    public string IdMarcaRenovado { get; set; } = null!;

    public int IdMedidaRenovado { get; set; }

    public string Medida { get; set; } = null!;

    public decimal? ProfundidadOriginal { get; set; }

    public virtual LlantasModelosRenovado LlantasModelosRenovado { get; set; } = null!;

    public virtual ICollection<LlantasRenovado> LlantasRenovados { get; set; } = new List<LlantasRenovado>();
}
