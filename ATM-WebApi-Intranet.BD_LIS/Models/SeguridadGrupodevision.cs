using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadGrupodevision
{
    public int IdGrupodevision { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Listanivel1 { get; set; } = null!;

    public string Listanivel2 { get; set; } = null!;

    public string Listanivel3 { get; set; } = null!;

    public string Listanivel4 { get; set; } = null!;

    public string Listanivel5 { get; set; } = null!;

    public string Listanivel6 { get; set; } = null!;

    public string Listaareas { get; set; } = null!;

    public virtual ICollection<SeguridadGrupodevisiondet> SeguridadGrupodevisiondets { get; set; } = new List<SeguridadGrupodevisiondet>();

    public virtual ICollection<SeguridadUsuario> SeguridadUsuarios { get; set; } = new List<SeguridadUsuario>();
}
