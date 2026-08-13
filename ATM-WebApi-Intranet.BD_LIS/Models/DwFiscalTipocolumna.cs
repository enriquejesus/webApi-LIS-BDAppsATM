using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DwFiscalTipocolumna
{
    public int TipoColumna { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? IdRenglonOrigen { get; set; }

    public int? IdReferenciaOrigen { get; set; }

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();

    public virtual DwFiscalTipocolumnaOrigen? IdRenglonOrigenNavigation { get; set; }
}
