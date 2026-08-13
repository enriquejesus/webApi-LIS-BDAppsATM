using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMarca
{
    public string IdMarca { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();

    public virtual ICollection<LlantasTipo> LlantasTipos { get; set; } = new List<LlantasTipo>();
}
