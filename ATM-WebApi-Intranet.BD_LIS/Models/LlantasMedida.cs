using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMedida
{
    public string IdMarca { get; set; } = null!;

    public int IdTipo { get; set; }

    public int IdMedida { get; set; }

    public string Medida { get; set; } = null!;

    public decimal Profundidad { get; set; }

    public string Capas { get; set; } = null!;

    public string? IdInsumo { get; set; }

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();

    public virtual ICollection<Llanta> Llanta { get; set; } = new List<Llanta>();

    public virtual LlantasTipo LlantasTipo { get; set; } = null!;
}
