using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRevconfigarchivoDet
{
    public int IdConfig { get; set; }

    public int Consecutivo { get; set; }

    public string Campo { get; set; } = null!;

    public string Nombrecampo { get; set; } = null!;

    public int? TipoOrigen { get; set; }

    public string? Formato { get; set; }

    public int Longitud { get; set; }

    public int TipodatoPb { get; set; }

    public string TipodatoDb { get; set; } = null!;

    public int Posicioninicial { get; set; }

    public int Posicionfinal { get; set; }

    public virtual TraficoRevconfigarchivo IdConfigNavigation { get; set; } = null!;
}
