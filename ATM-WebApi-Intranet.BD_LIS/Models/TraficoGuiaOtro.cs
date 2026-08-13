using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaOtro
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public decimal Monto { get; set; }

    public int Consecutivo { get; set; }

    public decimal MontoIvaOtro { get; set; }

    public string DescOtro { get; set; } = null!;

    public int IdOtro { get; set; }

    public decimal MontoNcargo { get; set; }

    public decimal MontoNcredito { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? MontoUnitario { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public decimal MontoRetencion { get; set; }

    public int Cpac { get; set; }

    public decimal? FactorRetencion { get; set; }

    public string? NumGuiaAsignado { get; set; }

    public string? NumGuiacp { get; set; }

    public int IdProveedor { get; set; }

    public int IdUnidadMedida { get; set; }

    public int Origen { get; set; }

    public string? Observacion { get; set; }

    public string? NoPartida { get; set; }

    public int? IdMvto { get; set; }

    public string? NumPredial { get; set; }

    public int Consecutivocp { get; set; }

    public int IdClaveUnidad { get; set; }

    public int IdProductoServicio { get; set; }

    public string Observaciones { get; set; } = null!;

    public string? LeyendaMoneda { get; set; }

    public string? CartaPorteOtro { get; set; }

    public int? ConsecOtroCp { get; set; }

    public string? Observaciones1 { get; set; }

    public int IdArearelacion { get; set; }

    public int NoGuiarelacion { get; set; }

    public string NumGuiarelacion { get; set; } = null!;

    public int IdAreaviaje { get; set; }

    public int NoViaje { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public decimal? MontoOriginal { get; set; }

    public decimal? Descuento { get; set; }

    public bool? Agrupado { get; set; }

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
