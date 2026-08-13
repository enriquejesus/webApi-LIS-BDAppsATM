using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContProcesoAsiento
{
    public int IdProceso { get; set; }

    public int Renasiento { get; set; }

    public int Orden { get; set; }

    public string Cargo { get; set; } = null!;

    public string Abono { get; set; } = null!;

    public string FuenteInformacion { get; set; } = null!;

    public int IdTipoasiento { get; set; }

    public string ConceptoIndividual { get; set; } = null!;

    public int PermitirDefault { get; set; }

    public int Permitirdetalle { get; set; }

    public int IdCaso { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ContProceso IdProcesoNavigation { get; set; } = null!;

    public virtual ContTipoasiento IdTipoasientoNavigation { get; set; } = null!;
}
