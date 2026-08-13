using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Pai
{
    public int IdPais { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdIdioma { get; set; }

    public string Region { get; set; } = null!;

    public int IdUnidadPeso { get; set; }

    public int IdUnidadVolumen { get; set; }

    public int IdUnidadDistancia { get; set; }

    public string Clave { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public int IdEmpresaModelo { get; set; }

    public virtual ICollection<Estado> Estados { get; set; } = new List<Estado>();

    public virtual EstatusCatalogo EstatusNavigation { get; set; } = null!;

    public virtual Idioma IdIdiomaNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadDistanciaNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadPesoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadVolumenNavigation { get; set; } = null!;
}
