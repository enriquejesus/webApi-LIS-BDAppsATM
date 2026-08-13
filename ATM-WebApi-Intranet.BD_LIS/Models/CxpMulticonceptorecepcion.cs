using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpMulticonceptorecepcion
{
    public int IdMulticonceptorecepcion { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdConcepto { get; set; }

    public int? GrupoContable { get; set; }

    public int? IdRenglonOrigen { get; set; }

    public int? IdReferenciaOrigen { get; set; }

    public bool? EsResico { get; set; }

    public bool? EsImpuestoCedular { get; set; }

    public virtual CxpConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual DwFiscalTipocolumnaOrigen? IdRenglonOrigenNavigation { get; set; }
}
