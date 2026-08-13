using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFacturaElectronica
{
    public int IdFactura { get; set; }

    public string NumGuia { get; set; } = null!;

    public int Status { get; set; }

    public string? MensajeError { get; set; }

    public int TipoDoc { get; set; }

    public int Accion { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int NoCredito { get; set; }

    public int NoCargo { get; set; }

    public int? Interfase { get; set; }

    public string NumGuiaOriginal { get; set; } = null!;

    public int NoAprobacion { get; set; }

    public int AnoAprobacion { get; set; }

    public string NoCertificado { get; set; } = null!;

    public string Serie { get; set; } = null!;

    public int Folio { get; set; }

    public int IdAddenda { get; set; }

    public int IdFormato { get; set; }

    public string Email { get; set; } = null!;

    public int ReimprimirReenviar { get; set; }

    public int OrigenDatos { get; set; }

    public int TipoCadena { get; set; }

    public string? CadenaSat1 { get; set; }

    public string? CadenaSat2 { get; set; }

    public string ValorQr { get; set; } = null!;

    public string Uuid { get; set; } = null!;

    public string NoCertificadoSat { get; set; } = null!;

    public string FechaTimbrado { get; set; } = null!;

    public string SelloContribuyente { get; set; } = null!;

    public string SelloProveedor { get; set; } = null!;

    public string? ErrorDescResp { get; set; }

    public string? FileNameResp { get; set; }

    public string? EstatusResp { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public int ComplementoNomina { get; set; }

    public int ReferenciaOrigen { get; set; }

    public int IdReferenciaOrigen { get; set; }

    public int IdAgrupacion { get; set; }

    public int TipoNomina { get; set; }

    public int Reexpedida { get; set; }

    public DateTime? FechaSolicitudCancelacion { get; set; }

    public string? DescEstatusCancelacion { get; set; }

    public int StatusCancel { get; set; }

    public string? WsPolizaEstatus { get; set; }

    public string? WsPolizaEstatusDesc { get; set; }

    public int? IdMotivoCancelacion { get; set; }

    public long? FolioExt { get; set; }

    public int? IdVersionCfdi { get; set; }

    public string? XmlText { get; set; }

    public string? CadenaOriginal { get; set; }

    public string? JsonTimbrado { get; set; }

    public string? PacTimbrado { get; set; }

    public string? ModoTimbrado { get; set; }

    public string? JsonCancelacion { get; set; }

    public string? RfcProvCertif { get; set; }

    public int IdEmbforaneo { get; set; }

    public int IdEmblocal { get; set; }

    public string? JsonConsultaCancelacion { get; set; }

    public int? IdNcreditog { get; set; }

    public string? JsonPdf { get; set; }

    public DateTime? FechaProcesoTimbrado { get; set; }

    public int? IntentosTimbrado { get; set; }

    public string? ValorQrCcp { get; set; }
}
