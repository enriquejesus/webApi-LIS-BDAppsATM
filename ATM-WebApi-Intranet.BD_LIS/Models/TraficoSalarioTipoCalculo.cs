using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioTipoCalculo
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<TraficoSalario> TraficoSalarios { get; set; } = new List<TraficoSalario>();
}
