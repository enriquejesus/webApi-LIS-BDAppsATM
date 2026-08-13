using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPagoContribucionesArchivo
{
    public int IdRenglonArchivo { get; set; }

    public int IdPago { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public bool Estatus { get; set; }

    public virtual ContPagoContribucione IdPagoNavigation { get; set; } = null!;
}
