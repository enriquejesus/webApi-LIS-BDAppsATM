using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSerieCp
{
    public int IdArea { get; set; }

    public int IdSeriecp { get; set; }

    public int IdPlaza { get; set; }

    public int TipoDoc { get; set; }

    public string NumSerie { get; set; } = null!;

    public int ConsecSeriecp { get; set; }

    public string? FormatoSerie { get; set; }

    public string? Consecutivo { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ICollection<TlocalCartaporte> TlocalCartaportes { get; set; } = new List<TlocalCartaporte>();
}
