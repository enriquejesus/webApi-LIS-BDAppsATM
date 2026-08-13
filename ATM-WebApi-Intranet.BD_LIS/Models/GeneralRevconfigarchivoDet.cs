using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralRevconfigarchivoDet
{
    public int IdConfig { get; set; }

    public int Consecutivo { get; set; }

    public string? Campo { get; set; }

    public string? Nombrecampo { get; set; }

    public int? TipoOrigen { get; set; }

    public string? Formato { get; set; }

    public int? Longitud { get; set; }

    public int? TipodatoPb { get; set; }

    public string? TipodatoDb { get; set; }

    public int? Posicioninicial { get; set; }

    public int? Posicionfinal { get; set; }

    public virtual GeneralRevconfigarchivo IdConfigNavigation { get; set; } = null!;
}
