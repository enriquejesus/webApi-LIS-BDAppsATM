using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DwFiscalTipocolumnaOrigen
{
    public int IdRenglon { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Estatus { get; set; }

    public virtual ICollection<CxpMulticonceptorecepcion> CxpMulticonceptorecepcions { get; set; } = new List<CxpMulticonceptorecepcion>();

    public virtual ICollection<DwFiscalTipocolumna> DwFiscalTipocolumnas { get; set; } = new List<DwFiscalTipocolumna>();
}
