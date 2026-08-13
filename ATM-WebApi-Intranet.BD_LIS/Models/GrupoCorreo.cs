using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GrupoCorreo
{
    public int IdGrupo { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<GrupoCorreosdet> GrupoCorreosdets { get; set; } = new List<GrupoCorreosdet>();

    public virtual ICollection<TraficoVendedore> TraficoVendedores { get; set; } = new List<TraficoVendedore>();
}
