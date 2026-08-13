using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalFactura
{
    public int IdRecepfact { get; set; }

    public int Factura { get; set; }

    public string? NumFactura { get; set; }

    public int? IdProveedor { get; set; }

    public DateTime? FechaFactura { get; set; }

    public int? IdXml { get; set; }

    public string Uuid { get; set; } = null!;

    public int? IdTipoDoc { get; set; }

    public int? ConceptoNoAnticipo { get; set; }

    public int? ConceptoOriginal { get; set; }

    public int? IdGrupoInformacion { get; set; }
}
