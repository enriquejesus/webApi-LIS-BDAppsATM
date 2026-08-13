using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaGeoreferencium
{
    public int IdRuta { get; set; }

    public int Consecutivo { get; set; }

    public string Etiqueta { get; set; } = null!;

    public int Orden { get; set; }

    public string TipoPunto { get; set; } = null!;

    public decimal Posx { get; set; }

    public decimal Posy { get; set; }

    public int Nivelzoom { get; set; }

    public int IdPlaza { get; set; }

    public int TipoGeoreferencia { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
