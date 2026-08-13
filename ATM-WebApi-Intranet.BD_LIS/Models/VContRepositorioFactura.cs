using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VContRepositorioFactura
{
    public int IdRecepfact { get; set; }

    public int IdFactura { get; set; }

    public int? IdArea { get; set; }

    public int? TipoOrigen { get; set; }

    public string? Origen { get; set; }

    public string? Referencia { get; set; }

    public string? Estatus { get; set; }

    public string? Poliza { get; set; }

    public string? Proveedor { get; set; }

    public string? Rfc { get; set; }

    public string? Folio { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Importe { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Retencion { get; set; }

    public decimal? Subtotal { get; set; }

    public int? IdXml { get; set; }

    public string Uuid { get; set; } = null!;

    public int? IdProveedor { get; set; }

    public int? Moneda { get; set; }

    public decimal? TipoCambio { get; set; }
}
