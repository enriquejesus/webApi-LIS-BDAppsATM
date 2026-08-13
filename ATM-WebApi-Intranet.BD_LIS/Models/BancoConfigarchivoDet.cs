using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoConfigarchivoDet
{
    public int IdConfig { get; set; }

    public int Consecutivo { get; set; }

    public string Campo { get; set; } = null!;

    public string Nombrecampo { get; set; } = null!;

    public int Longitud { get; set; }

    public int TipodatoPb { get; set; }

    public string TipodatoDb { get; set; } = null!;

    public int Posicioninicial { get; set; }

    public int Posicionfinal { get; set; }

    public int? ExportarCampo { get; set; }

    public int ExportEncabezado { get; set; }

    public virtual BancoConfigarchivo IdConfigNavigation { get; set; } = null!;
}
