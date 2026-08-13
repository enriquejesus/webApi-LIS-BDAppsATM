using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFormatoconsultaremolquesCampo
{
    public int IdCampo { get; set; }

    public string Nombrecampo { get; set; } = null!;

    public virtual ICollection<DespFormatoconsultaremolquesdet> DespFormatoconsultaremolquesdets { get; set; } = new List<DespFormatoconsultaremolquesdet>();
}
