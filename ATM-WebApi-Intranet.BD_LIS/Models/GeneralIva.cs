using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralIva
{
    public int IdIva { get; set; }

    public decimal? FactorIva { get; set; }

    public string TipoIva { get; set; } = null!;

    public int Ingresos { get; set; }

    public int Egresos { get; set; }

    public string Estatus { get; set; } = null!;

    public string? AuxiliarIngresos { get; set; }

    public string? AuxiliarEgresos { get; set; }

    public int? IdImpuesto { get; set; }

    public int? IdTipoFactor { get; set; }

    public string Csegmento1 { get; set; } = null!;

    public string Csegmento2 { get; set; } = null!;

    public string Csegmento3 { get; set; } = null!;

    public string Csegmento4 { get; set; } = null!;

    public string Csegmento5 { get; set; } = null!;

    public string Csegmento6 { get; set; } = null!;

    public string Asegmento1 { get; set; } = null!;

    public string Asegmento2 { get; set; } = null!;

    public string Asegmento3 { get; set; } = null!;

    public string Asegmento4 { get; set; } = null!;

    public string Asegmento5 { get; set; } = null!;

    public string Asegmento6 { get; set; } = null!;

    public int? IdConceptoRef { get; set; }

    public int? IdConceptoMo { get; set; }

    public int? IdConceptoOste { get; set; }

    public int? IdObjetoImpuesto { get; set; }

    public int? IdConceptoCxp { get; set; }

    public virtual ICollection<ContCtasiva> ContCtasivas { get; set; } = new List<ContCtasiva>();

    public virtual ICollection<CxpAnticipo> CxpAnticipos { get; set; } = new List<CxpAnticipo>();

    public virtual ICollection<CxpRecepfactMulticoncepto> CxpRecepfactMulticonceptos { get; set; } = new List<CxpRecepfactMulticoncepto>();

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();

    public virtual SatImpuesto? IdImpuestoNavigation { get; set; }

    public virtual SatObjetoImpuesto? IdObjetoImpuestoNavigation { get; set; }

    public virtual SatTipoFactor? IdTipoFactorNavigation { get; set; }

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual ICollection<TraficoCasetum> TraficoCaseta { get; set; } = new List<TraficoCasetum>();

    public virtual ICollection<TraficoConcepto> TraficoConceptos { get; set; } = new List<TraficoConcepto>();

    public virtual ICollection<TraficoFacturaIaveRelacion> TraficoFacturaIaveRelacions { get; set; } = new List<TraficoFacturaIaveRelacion>();

    public virtual ICollection<TraficoFacturaIave> TraficoFacturaIaves { get; set; } = new List<TraficoFacturaIave>();

    public virtual ICollection<TraficoRenglonComp> TraficoRenglonComps { get; set; } = new List<TraficoRenglonComp>();

    public virtual ICollection<TraficoRenglonLiquidacion> TraficoRenglonLiquidacions { get; set; } = new List<TraficoRenglonLiquidacion>();
}
