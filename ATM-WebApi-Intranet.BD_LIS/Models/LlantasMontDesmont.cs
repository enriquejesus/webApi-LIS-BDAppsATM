using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMontDesmont
{
    public string TipoMovimiento { get; set; } = null!;

    public int IdCausa { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Desecho { get; set; }

    public virtual ICollection<LlantasMvto> LlantasMvtos { get; set; } = new List<LlantasMvto>();
}
