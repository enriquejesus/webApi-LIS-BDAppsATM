using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaCancel
{
    public int ClasificacionDoc { get; set; }

    public int TipoDoc { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int IdFraccion { get; set; }

    public int PlazaEmision { get; set; }

    public int ConducirDe { get; set; }

    public int ConducirA { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdArea { get; set; }

    public int IdAreaFacturacion { get; set; }

    public int NoGuia { get; set; }

    public int IdCliente { get; set; }

    public int IdPersonal { get; set; }

    public int NoViaje { get; set; }

    public int IdRemitente { get; set; }

    public int IdDestinatario { get; set; }

    public int? IdCondujo { get; set; }

    public int? KmsGuia { get; set; }

    public decimal Flete { get; set; }

    public decimal Seguro { get; set; }

    public decimal Maniobras { get; set; }

    public decimal Autopistas { get; set; }

    public decimal Otros { get; set; }

    public decimal Subtotal { get; set; }

    public decimal IvaGuia { get; set; }

    public decimal? CobroViajeKms { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public DateTime FechaGuia { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public decimal? ValorUnitario { get; set; }

    public decimal? ConvenidoTonelada { get; set; }

    public decimal ConvOperador { get; set; }

    public decimal ConvPermisionario { get; set; }

    public string NumGuia { get; set; } = null!;

    public string? IdRemolque1 { get; set; }

    public string? IdUnidad { get; set; }

    public string? RecogerEn { get; set; }

    public string? EntregarEn { get; set; }

    public string? ValorDeclarado { get; set; }

    public string? ObservacionesGuia { get; set; }

    public string? NoRemision { get; set; }

    public string? MotivoCancelacion { get; set; }

    public string? ObsCobranza { get; set; }

    public string? IdRemolque2 { get; set; }

    public string Prestamo { get; set; } = null!;

    public string? Unidadplaca { get; set; }

    public string? Unidadtipo { get; set; }

    public string? Rem1placa { get; set; }

    public string? Rem1tipo { get; set; }

    public string? Rem2placa { get; set; }

    public string? Rem2tipo { get; set; }

    public string? Personalnombre { get; set; }

    public string TipoPago { get; set; } = null!;

    public string StatusGuia { get; set; } = null!;

    public string TipoCobro { get; set; } = null!;

    public decimal? MontoRetencion { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public int? IdTipoOperacion { get; set; }

    public int IdCompania { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;
}
