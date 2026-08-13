using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsFacturaCfdiRelacionado
{
    public int IdCfdiRelacionado { get; set; }

    public int IdFacturacons { get; set; }

    public int IdTipoRelacion { get; set; }

    public string Uuid { get; set; } = null!;

    public string NumFactura { get; set; } = null!;

    public int IdAreaRel { get; set; }

    public int NoGuiaRel { get; set; }

    public virtual ConsFactura IdFacturaconsNavigation { get; set; } = null!;

    public virtual SatTipoRelacionCfdi IdTipoRelacionNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
