using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFormatoconsultaremolque
{
    public int IdFormato { get; set; }

    public string NumFormato { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? Vistasql { get; set; }

    public virtual ICollection<DespFormatoconsultaremolquesdet> DespFormatoconsultaremolquesdets { get; set; } = new List<DespFormatoconsultaremolquesdet>();
}
