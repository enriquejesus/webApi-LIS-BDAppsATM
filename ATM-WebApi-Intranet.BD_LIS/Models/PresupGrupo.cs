using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupGrupo
{
    public int IdResponsable { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<PresupGpoIndicador> PresupGpoIndicadors { get; set; } = new List<PresupGpoIndicador>();

    public virtual ICollection<PresupIndicador> PresupIndicadors { get; set; } = new List<PresupIndicador>();
}
