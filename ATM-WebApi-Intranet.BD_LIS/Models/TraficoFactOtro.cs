using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFactOtro
{
    public int IdOtro { get; set; }

    public string NumOtro { get; set; } = null!;

    public string DescOtro { get; set; } = null!;

    public decimal IvaOtro { get; set; }

    public string Clasificacion { get; set; } = null!;

    public string? CtaOtro { get; set; }

    public string? SubCtaOtro { get; set; }

    public string? CtaIvaOtro { get; set; }

    public string? SubCtaIvaOtro { get; set; }

    public decimal PorcRetencion { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdUnidadMedida { get; set; }

    public string? Partida { get; set; }

    public bool DesglosaLeyenda { get; set; }

    public int? IdClaveUnidad { get; set; }

    public int? IdProductoServicio { get; set; }

    public string? CargaDescarga { get; set; }

    public int Agrupar { get; set; }

    public decimal? ComisionExtras { get; set; }

    public int? IdConceptoTrafico { get; set; }

    public int? IdObjetoImpuesto { get; set; }

    public int? IdConceptoCxp { get; set; }

    public int DesglosaRetencion { get; set; }

    public decimal? PagoOperador { get; set; }

    public virtual ICollection<ConsFacturaOtro> ConsFacturaOtros { get; set; } = new List<ConsFacturaOtro>();

    public virtual ICollection<ConsSeguro> ConsSeguros { get; set; } = new List<ConsSeguro>();

    public virtual ICollection<ContConceptoing> ContConceptoings { get; set; } = new List<ContConceptoing>();

    public virtual SatClaveUnidad? IdClaveUnidadNavigation { get; set; }

    public virtual SatObjetoImpuesto? IdObjetoImpuestoNavigation { get; set; }

    public virtual SatProductoServicio? IdProductoServicioNavigation { get; set; }

    public virtual ICollection<TlocalCartaporteOtro> TlocalCartaporteOtros { get; set; } = new List<TlocalCartaporteOtro>();

    public virtual ICollection<TlocalDemorasCpto> TlocalDemorasCptos { get; set; } = new List<TlocalDemorasCpto>();

    public virtual ICollection<TlocalMovCargoCte> TlocalMovCargoCtes { get; set; } = new List<TlocalMovCargoCte>();

    public virtual ICollection<TlocalPuente> TlocalPuenteCptoCobroCteMexNavigations { get; set; } = new List<TlocalPuente>();

    public virtual ICollection<TlocalPuente> TlocalPuenteCptoCobroCteUsaNavigations { get; set; } = new List<TlocalPuente>();

    public virtual ICollection<TlocalPuentesCasetum> TlocalPuentesCaseta { get; set; } = new List<TlocalPuentesCasetum>();

    public virtual ICollection<TraficoCpac> TraficoCpacs { get; set; } = new List<TraficoCpac>();

    public virtual ICollection<TraficoGuiaOtro> TraficoGuiaOtros { get; set; } = new List<TraficoGuiaOtro>();

    public virtual ICollection<TraficoOtrofamilium> TraficoOtrofamilia { get; set; } = new List<TraficoOtrofamilium>();

    public virtual ICollection<TraficoRenglonNcargo> TraficoRenglonNcargos { get; set; } = new List<TraficoRenglonNcargo>();

    public virtual ICollection<TraficoRenglonNcredito> TraficoRenglonNcreditos { get; set; } = new List<TraficoRenglonNcredito>();
}
