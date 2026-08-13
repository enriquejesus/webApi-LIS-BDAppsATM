using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralNivelesconfig
{
    public string EtiquetaNivel1 { get; set; } = null!;

    public string EtiquetaNivel2 { get; set; } = null!;

    public string EtiquetaNivel3 { get; set; } = null!;

    public string EtiquetaNivel4 { get; set; } = null!;

    public string EtiquetaNivel5 { get; set; } = null!;

    public string EtiquetaNivel6 { get; set; } = null!;

    public string EtiquetaNivel7 { get; set; } = null!;

    public int MostrarNivel1 { get; set; }

    public int MostrarNivel2 { get; set; }

    public int MostrarNivel3 { get; set; }

    public int MostrarNivel4 { get; set; }

    public int MostrarNivel5 { get; set; }

    public int MostrarNivel6 { get; set; }
}
