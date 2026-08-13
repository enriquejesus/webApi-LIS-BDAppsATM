using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EstatusCatalogo
{
    public string Estatus { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<AlarmaAviso> AlarmaAvisos { get; set; } = new List<AlarmaAviso>();

    public virtual ICollection<AlarmaAvisosTipo> AlarmaAvisosTipos { get; set; } = new List<AlarmaAvisosTipo>();

    public virtual ICollection<ConsultaVistaUsuario> ConsultaVistaUsuarios { get; set; } = new List<ConsultaVistaUsuario>();

    public virtual ICollection<Estado> Estados { get; set; } = new List<Estado>();

    public virtual ICollection<EstatusCatalogoIdioma> EstatusCatalogoIdiomas { get; set; } = new List<EstatusCatalogoIdioma>();

    public virtual ICollection<Idioma> Idiomas { get; set; } = new List<Idioma>();

    public virtual ICollection<Pai> Pais { get; set; } = new List<Pai>();
}
