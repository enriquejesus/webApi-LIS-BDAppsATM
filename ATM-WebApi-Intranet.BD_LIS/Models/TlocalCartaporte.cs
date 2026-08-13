using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalCartaporte
{
    public int IdArea { get; set; }

    public int IdCartaporte { get; set; }

    public string StatusCp { get; set; } = null!;

    public int ClasificacionDoc { get; set; }

    public DateTime FechaCp { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int IdCliente { get; set; }

    public int IdPersonal { get; set; }

    public int IdRemitente { get; set; }

    public int IdDestinatario { get; set; }

    public decimal Flete { get; set; }

    public decimal Seguro { get; set; }

    public decimal Maniobras { get; set; }

    public decimal Autopistas { get; set; }

    public decimal Otros { get; set; }

    public decimal Subtotal { get; set; }

    public decimal IvaCp { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int TipoDoc { get; set; }

    public int IdOrigenMov { get; set; }

    public int IdDestinoMov { get; set; }

    public int IdFraccion { get; set; }

    public int PlazaEmision { get; set; }

    public int IdTipoMoneda { get; set; }

    public string NumCartaporte { get; set; } = null!;

    public string? NoCarta { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public string? IdRemolque1 { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? IdUnidad { get; set; }

    public string? RecogerEn { get; set; }

    public string? EntregarEn { get; set; }

    public string? ValorDeclarado { get; set; }

    public string? Observaciones { get; set; }

    public string? NoRemision { get; set; }

    public string? MotivoCancelacion { get; set; }

    public string? IdIngreso { get; set; }

    public string? Unidadplaca { get; set; }

    public string? Unidadtipo { get; set; }

    public string? Rem1placa { get; set; }

    public string? Rem1tipo { get; set; }

    public string? Rem2placa { get; set; }

    public string? Rem2tipo { get; set; }

    public string? Personalnombre { get; set; }

    public decimal FactorIva { get; set; }

    public decimal MontoComisiontercero { get; set; }

    public string? IdLinearem1 { get; set; }

    public int TipoOrigen { get; set; }

    public string? NoPoliza { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal MontoRetenciontercero { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public int? IdTercero { get; set; }

    public string? Campo3 { get; set; }

    public int IdSolicitud { get; set; }

    public int? IdSeriecp { get; set; }

    public int PlazaOrigen { get; set; }

    public int PlazaDestino { get; set; }

    public int Aceptado { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TlocalSerieCp? IdSeriecpNavigation { get; set; }

    public virtual TlocalSolicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual ICollection<TlocalCartaporteOtro> TlocalCartaporteOtros { get; set; } = new List<TlocalCartaporteOtro>();

    public virtual ICollection<TlocalRenglonCartaporte> TlocalRenglonCartaportes { get; set; } = new List<TlocalRenglonCartaporte>();
}
