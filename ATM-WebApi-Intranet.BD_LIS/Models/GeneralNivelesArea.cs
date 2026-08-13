using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralNivelesArea
{
    public string NombrecortoN7 { get; set; } = null!;

    public string NombrelargoN7 { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdNivel1 { get; set; }

    public string NombrecortoN1 { get; set; } = null!;

    public string NombrelargoN1 { get; set; } = null!;

    public int IdNivel2 { get; set; }

    public string NombrecortoN2 { get; set; } = null!;

    public string NombrelargoN2 { get; set; } = null!;

    public int IdRazon { get; set; }

    public string NombrecortoN3 { get; set; } = null!;

    public string NombrelargoN3 { get; set; } = null!;

    public int IdNivel4 { get; set; }

    public string NombrecortoN4 { get; set; } = null!;

    public string NombrelargoN4 { get; set; } = null!;

    public int IdNivel5 { get; set; }

    public string NombrecortoN5 { get; set; } = null!;

    public string NombrelargoN5 { get; set; } = null!;

    public int IdNivel6 { get; set; }

    public string NombrecortoN6 { get; set; } = null!;

    public string NombrelargoN6 { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralNivel1 IdNivel1Navigation { get; set; } = null!;

    public virtual GeneralNivel2 IdNivel2Navigation { get; set; } = null!;

    public virtual GeneralNivel4 IdNivel4Navigation { get; set; } = null!;

    public virtual GeneralNivel5 IdNivel5Navigation { get; set; } = null!;

    public virtual GeneralNivel6 IdNivel6Navigation { get; set; } = null!;

    public virtual ComprasRazonSocial IdRazonNavigation { get; set; } = null!;
}
