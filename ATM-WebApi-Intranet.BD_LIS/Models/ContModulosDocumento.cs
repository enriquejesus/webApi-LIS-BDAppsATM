using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContModulosDocumento
{
    public int IdModulo { get; set; }

    public int IdDocumento { get; set; }

    public string Documento { get; set; } = null!;

    public bool IndGeneraPoliza { get; set; }

    public bool IndGeneraAsientoFiscal { get; set; }

    public bool IndVigente { get; set; }

    public virtual ICollection<ContCierreDetD> ContCierreDetDs { get; set; } = new List<ContCierreDetD>();

    public virtual ContModulo IdModuloNavigation { get; set; } = null!;
}
