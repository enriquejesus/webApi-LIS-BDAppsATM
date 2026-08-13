using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EtiquetaIdioma
{
    public int IdIdioma { get; set; }

    public string IdEtiqueta { get; set; } = null!;

    public string NombreEstandar { get; set; } = null!;

    public virtual Etiquetum IdEtiquetaNavigation { get; set; } = null!;

    public virtual Idioma IdIdiomaNavigation { get; set; } = null!;
}
