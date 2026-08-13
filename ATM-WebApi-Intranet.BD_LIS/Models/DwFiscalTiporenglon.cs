using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DwFiscalTiporenglon
{
    public int TipoRenglon { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();
}
