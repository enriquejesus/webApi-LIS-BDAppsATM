using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConcepto
{
    public int IdConcepto { get; set; }

    public string DescConcepto { get; set; } = null!;

    public string Cuenta { get; set; } = null!;

    public string Subcta { get; set; } = null!;

    public string Ssbcta { get; set; } = null!;

    public string CCostos { get; set; } = null!;

    public decimal IvaConcepto { get; set; }

    public string? Auxiliar1 { get; set; }

    public int? TipoConcepto { get; set; }

    public int? NaturalezaConcepto { get; set; }

    public int? Imprimible { get; set; }

    public int HabilitaConcepto { get; set; }

    public int? IdGpogasto { get; set; }

    public string StatusConcepto { get; set; } = null!;

    public int EnviarFortia { get; set; }

    public int? ConceptoFortia { get; set; }

    public int IdIva { get; set; }

    public int? ConceptoFiscal { get; set; }

    public int TraficoLocalForaneo { get; set; }

    public string? EfectoIetu { get; set; }

    public int Clasificacion { get; set; }

    public int Facilidad { get; set; }

    public int Impgts { get; set; }

    public int ConceptoCredito { get; set; }

    public int Impuesto { get; set; }

    public int Abono { get; set; }

    public int? TipoPago { get; set; }

    public string Campo1 { get; set; } = null!;

    public int IdComplemento { get; set; }

    public int IdComplementoAtributo { get; set; }

    public int TipoPagoNom { get; set; }

    public int FormaPagoNom { get; set; }

    public string? AgrupadorConcepto { get; set; }

    public byte? ValidoParaAnticipo { get; set; }

    public int BanderaTimbre { get; set; }

    public int AfectaPensionAlime { get; set; }

    public string? TipoPagoLayout { get; set; }

    public int? ConceptoCriterio { get; set; }

    public int? ReferenciarViaje { get; set; }

    public int ReferenciarAdicional { get; set; }

    public string? EtiquetaReferencia { get; set; }

    public int? ConceptoCriterioMonto { get; set; }

    public decimal? PorcRetencion { get; set; }

    public int IdRetencion { get; set; }

    public int IdClasificacion { get; set; }

    public bool? EsDiferenciaGastos { get; set; }

    public bool? EsDiferenciaDiesel { get; set; }

    public string? DescripcionAgrupadora { get; set; }

    public int? IdEventoSfera { get; set; }

    public int? IdOtro { get; set; }

    public decimal MontoMin { get; set; }

    public decimal MontoMax { get; set; }

    public string SegmentoContable { get; set; } = null!;

    public int EsFiscal { get; set; }

    public int ConceptoCriterioTeatsa { get; set; }

    public decimal MontoCriterioTeatsa { get; set; }

    public virtual ICollection<ContConceptoliq> ContConceptoliqs { get; set; } = new List<ContConceptoliq>();

    public virtual ICollection<DespConvenioAnticipodet> DespConvenioAnticipodets { get; set; } = new List<DespConvenioAnticipodet>();

    public virtual TraficoConceptoClasificacion IdClasificacionNavigation { get; set; } = null!;

    public virtual TraficoGpogasto? IdGpogastoNavigation { get; set; }

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual ICollection<PersonalCatCategoriaSueldo> PersonalCatCategoriaSueldos { get; set; } = new List<PersonalCatCategoriaSueldo>();

    public virtual ICollection<RhoConcepto> RhoConceptos { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoes { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoSolicitudPago> RhoSolicitudPagos { get; set; } = new List<RhoSolicitudPago>();

    public virtual ICollection<RhoTipoAdeudo> RhoTipoAdeudos { get; set; } = new List<RhoTipoAdeudo>();

    public virtual ICollection<TlocalDemorasCpto> TlocalDemorasCptos { get; set; } = new List<TlocalDemorasCpto>();

    public virtual ICollection<TlocalMovCargoOp> TlocalMovCargoOps { get; set; } = new List<TlocalMovCargoOp>();

    public virtual ICollection<TlocalPuente> TlocalPuenteConceptoPagoOpMexNavigations { get; set; } = new List<TlocalPuente>();

    public virtual ICollection<TlocalPuente> TlocalPuenteConceptoPagoOpUsaNavigations { get; set; } = new List<TlocalPuente>();

    public virtual ICollection<TraficoConceptoIetu> TraficoConceptoIetus { get; set; } = new List<TraficoConceptoIetu>();

    public virtual ICollection<TraficoConceptocalculado> TraficoConceptocalculados { get; set; } = new List<TraficoConceptocalculado>();

    public virtual ICollection<TraficoRenglonAnticipo> TraficoRenglonAnticipos { get; set; } = new List<TraficoRenglonAnticipo>();

    public virtual ICollection<TraficoRenglonComp> TraficoRenglonComps { get; set; } = new List<TraficoRenglonComp>();

    public virtual ICollection<TraficoRenglonLiquidacion> TraficoRenglonLiquidacions { get; set; } = new List<TraficoRenglonLiquidacion>();
}
