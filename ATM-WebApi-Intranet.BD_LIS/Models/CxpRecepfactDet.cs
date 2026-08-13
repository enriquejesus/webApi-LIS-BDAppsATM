using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRecepfactDet
{
    public int IdRecepfact { get; set; }

    public int IdRecepfactdet { get; set; }

    public int Renglon { get; set; }

    public string NumFactura { get; set; } = null!;

    public int? IdConcepto { get; set; }

    public DateTime FechaVence { get; set; }

    public string? StatusRecepfactdet { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaPago { get; set; }

    public decimal MontoIvafact { get; set; }

    public decimal MontoFact { get; set; }

    public decimal MontoPago { get; set; }

    public decimal MontoNcredito { get; set; }

    public decimal MontoIvancredito { get; set; }

    public decimal MontoNcargo { get; set; }

    public int Diascredito { get; set; }

    public decimal MontoIvancargo { get; set; }

    public int TipoOrigen { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal MontoReth { get; set; }

    public decimal MontoAnticipo { get; set; }

    public int? DocAreaorigen { get; set; }

    public int? DocOrigen { get; set; }

    public string? FacturaRef { get; set; }

    public int? IdRecepfactref { get; set; }

    public int? Renglonref { get; set; }

    public int TipoDoc { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdTipoMoneda { get; set; }

    public string? Multiconcepto { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public int? IdMonedaBase { get; set; }

    public DateTime? FechaDoc { get; set; }

    public decimal? RetencionCuatroporciento { get; set; }

    public decimal? RetencionOtroporcentaje { get; set; }

    public int? IdLote { get; set; }

    public string? NoPolizaDev { get; set; }

    public DateTime? FechaContabilizadoDev { get; set; }

    public int SubtipoOrigen { get; set; }

    public int IdDocRecibido { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public decimal? PorcIvaFact { get; set; }

    public decimal? PorcIvaNcredito { get; set; }

    public decimal? PorcIvaNcargo { get; set; }

    public decimal MontoRethNcargo { get; set; }

    public decimal MontoRethNcredito { get; set; }

    public int? IdVale { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? IdOrdenCompra { get; set; }

    public decimal MontoIvaAnt { get; set; }

    public string? NoPolizaFiscal { get; set; }

    public int ValidarIva { get; set; }

    public int? IdXml { get; set; }

    public string Uuid { get; set; } = null!;

    public string? Referencia { get; set; }

    public string? NoPolizaIva { get; set; }

    public DateTime? FechaContabilizadoIva { get; set; }

    public bool? IndNotacredPagada { get; set; }

    public string? NumSerieAux { get; set; }

    public string? NumFolioAux { get; set; }

    public decimal? MontoTipoCambioAjuste { get; set; }

    public int? AplicaDiot { get; set; }

    public decimal? MontoAplicado { get; set; }

    public decimal? MontoSaldar { get; set; }

    public int? IdGrupoInformacion { get; set; }

    public virtual ICollection<CxpNcargopendiente> CxpNcargopendientes { get; set; } = new List<CxpNcargopendiente>();

    public virtual ICollection<CxpPagare> CxpPagares { get; set; } = new List<CxpPagare>();

    public virtual ICollection<CxpRecepfactMulticoncepto> CxpRecepfactMulticonceptos { get; set; } = new List<CxpRecepfactMulticoncepto>();

    public virtual ICollection<CxpRegistroEvalProveedor> CxpRegistroEvalProveedors { get; set; } = new List<CxpRegistroEvalProveedor>();

    public virtual CxpConcepto? IdConceptoNavigation { get; set; }

    public virtual CxpRecepfact IdRecepfactNavigation { get; set; } = null!;

    public virtual CxpRecepfactDetTipoOrigen TipoOrigenNavigation { get; set; } = null!;
}
