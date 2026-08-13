using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasTipo
{
    public string IdMarca { get; set; } = null!;

    public int IdTipo { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();

    public virtual LlantasMarca IdMarcaNavigation { get; set; } = null!;

    public virtual ICollection<Llanta> Llanta { get; set; } = new List<Llanta>();

    public virtual ICollection<LlantasMedida> LlantasMedida { get; set; } = new List<LlantasMedida>();
}
