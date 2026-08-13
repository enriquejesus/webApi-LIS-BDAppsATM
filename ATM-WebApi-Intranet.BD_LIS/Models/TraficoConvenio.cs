using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvenio
{
    public int IdCliente { get; set; }

    public int IdArea { get; set; }

    public int IdConvenio { get; set; }

    public int IdDestinatario { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdFraccion { get; set; }

    public int? IdProducto { get; set; }

    public int? Embalaje { get; set; }

    public int? IdRemitente2 { get; set; }

    public int? IdDestinatario2 { get; set; }

    public int? IdOrigen2 { get; set; }

    public int? IdDestino2 { get; set; }

    public int? IdFraccion2 { get; set; }

    public int? IdProducto2 { get; set; }

    public int? Embalaje2 { get; set; }

    public int? IdRuta { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int ConducirDe { get; set; }

    public int ConducirA { get; set; }

    public int NoEjes { get; set; }

    public int ValidaNoEjes { get; set; }

    public int? IdSector { get; set; }

    public int? IdSubsector { get; set; }

    public decimal? ValorUnitario { get; set; }

    public decimal? ConvenidoTonelada { get; set; }

    public decimal? Flete { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Maniobras { get; set; }

    public decimal? Autopistas { get; set; }

    public decimal? Otros { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? IvaGuia { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal Peso { get; set; }

    public decimal VolumenM3 { get; set; }

    public decimal? PesoEstimado { get; set; }

    public decimal? Importe { get; set; }

    public decimal? ValorUnitario2 { get; set; }

    public decimal? ConvenidoTonelada2 { get; set; }

    public decimal? Flete2 { get; set; }

    public decimal? Seguro2 { get; set; }

    public decimal? Maniobras2 { get; set; }

    public decimal? Autopistas2 { get; set; }

    public decimal? Otros2 { get; set; }

    public decimal? Subtotal2 { get; set; }

    public decimal? IvaGuia2 { get; set; }

    public decimal? Cantidad2 { get; set; }

    public decimal? Peso2 { get; set; }

    public decimal? VolumenM32 { get; set; }

    public decimal? PesoEstimado2 { get; set; }

    public decimal? Importe2 { get; set; }

    public decimal? CobroViajesKms { get; set; }

    public decimal? CobroViajesKms2 { get; set; }

    public decimal? ConvOperador { get; set; }

    public decimal? ConvPermisionario { get; set; }

    public decimal TipoCambioConvenio { get; set; }

    public string? DescConvenio { get; set; }

    public string? RecogerEn { get; set; }

    public string? EntregarEn { get; set; }

    public string? ValorDeclarado { get; set; }

    public string? ObservacionesGuia { get; set; }

    public string? DescripcionProducto { get; set; }

    public string? RecogerEn2 { get; set; }

    public string? EntregarEn2 { get; set; }

    public string? ValorDeclarado2 { get; set; }

    public string? ObservacionesGuia2 { get; set; }

    public string? DescripcionProducto2 { get; set; }

    public string? TipoFacturacion { get; set; }

    public string? TipoPago { get; set; }

    public string? TipoPago2 { get; set; }

    public string? Regreso { get; set; }

    public string? TipoCobro { get; set; }

    public string? TipoCobro2 { get; set; }

    public int IdDestino { get; set; }

    public string? ControlPago { get; set; }

    public int IdMonedaPermisionario { get; set; }

    public decimal TipoCambioPermisionario { get; set; }

    public decimal ConvPermisionarioorigen { get; set; }

    public DateTime? FechaSigNegociacion { get; set; }

    public int? IdVendedor { get; set; }

    public int IdTipoOperacion { get; set; }

    public string? TipoServ { get; set; }

    public int Status { get; set; }

    public int KmsCpac { get; set; }

    public int TipoCpac { get; set; }

    public decimal? TipoCambioOperador { get; set; }

    public DateTime? FCariniProg { get; set; }

    public DateTime? FCarfinProg { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public DateTime? FDesfinProg { get; set; }

    public int IdContrato { get; set; }

    public string? Zona { get; set; }

    public int? KmsViaje { get; set; }

    public int ConvEspecial { get; set; }

    public int IdAreaAnt { get; set; }

    public int IdClienteAnt { get; set; }

    public int IdConvenioAnt { get; set; }

    public int IdIva { get; set; }

    public decimal FactorIva { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public byte? CambioDivisa { get; set; }

    public int IdConvenioChrysler { get; set; }

    public string Cpo { get; set; } = null!;

    public string TipoCobroOp { get; set; } = null!;

    public decimal CobroViajeOp { get; set; }

    public decimal? Cpac { get; set; }

    public decimal? Cruces { get; set; }

    public string? FleteXMvto { get; set; }

    public bool? RequiereManiobra { get; set; }

    public string GrupoEmpresas { get; set; } = null!;

    public int FacturarA { get; set; }

    public int StatusVigencia { get; set; }

    public DateOnly? FechaIni { get; set; }

    public DateOnly? FechaFin { get; set; }

    public int IdRemitenteDos { get; set; }

    public int IdDestinatarioDos { get; set; }

    public decimal? MontoFactorS { get; set; }

    public decimal? MontoFactorF { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int IdTipoExportacion { get; set; }

    public int? IdRegimenAduanero { get; set; }

    public int? IdRetencion { get; set; }

    public decimal? Retencion { get; set; }

    public int? IdObjetoImpuesto { get; set; }

    public decimal? DescuentoFlete { get; set; }

    public decimal? PorcentajeDescuentoFlete { get; set; }

    public decimal CobroLavado { get; set; }

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;

    public virtual TraficoCliente IdDestinatarioNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdDestinoNavigation { get; set; } = null!;

    public virtual TraficoPlaza? IdOrigenNavigation { get; set; }

    public virtual TraficoCliente? IdRemitenteNavigation { get; set; }

    public virtual SatTipoExportacion IdTipoExportacionNavigation { get; set; } = null!;

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual TraficoVendedore? IdVendedorNavigation { get; set; }

    public virtual ICollection<TraficoConvCambtarifa> TraficoConvCambtarifas { get; set; } = new List<TraficoConvCambtarifa>();
}
