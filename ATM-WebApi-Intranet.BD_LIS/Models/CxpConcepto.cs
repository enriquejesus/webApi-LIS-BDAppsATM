using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpConcepto
{
    public int IdConcepto { get; set; }

    public string NumConcepto { get; set; } = null!;

    public string DescConcepto { get; set; } = null!;

    public decimal? PorcIva { get; set; }

    public decimal? PorcRetencion { get; set; }

    public string? Status { get; set; }

    public int IdTipoperacion { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? Ietu { get; set; }

    public string? ReqNumGuia { get; set; }

    public int? Tipomonto { get; set; }

    public int? ConceptoIva { get; set; }

    public int? ConceptoIvaId { get; set; }

    public int? ConceptoRetflete { get; set; }

    public int? ConceptoRetfleteId { get; set; }

    public int? ConceptoRetIvahon { get; set; }

    public int? ConceptoRetIvahonId { get; set; }

    public int? ConceptoRetHon { get; set; }

    public int? ConceptoRetHonId { get; set; }

    public int? ConceptoRetArrend { get; set; }

    public int? ConceptoRetArrendId { get; set; }

    public int? ConceptoRetIvaArrend { get; set; }

    public int? ConceptoRetIvaArrendId { get; set; }

    public int? ConceptoRetOtro { get; set; }

    public int? ConceptoRetOtroId { get; set; }

    public int? IdConceptoFact { get; set; }

    public bool? DesgloseMe { get; set; }

    public bool? EsIvaAcreditable { get; set; }

    public virtual ICollection<ContConceptoCxP> ContConceptoCxPs { get; set; } = new List<ContConceptoCxP>();

    public virtual ICollection<CxpAnticipo> CxpAnticipos { get; set; } = new List<CxpAnticipo>();

    public virtual ICollection<CxpMulticonceptorecepcion> CxpMulticonceptorecepcions { get; set; } = new List<CxpMulticonceptorecepcion>();

    public virtual ICollection<CxpRecepfactDet> CxpRecepfactDets { get; set; } = new List<CxpRecepfactDet>();

    public virtual ICollection<CxpRecepfactMulticoncepto> CxpRecepfactMulticonceptos { get; set; } = new List<CxpRecepfactMulticoncepto>();
}
