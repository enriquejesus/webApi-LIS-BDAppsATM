using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class CatComponentesInspeccion
{
    public int IdComponente { get; set; }

    public string TipoUnidad { get; set; } = null!;

    public string Zona { get; set; } = null!;

    public string NombreComponente { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<InspeccionDetalleFalla> InspeccionDetalleFallas { get; set; } = new List<InspeccionDetalleFalla>();
}
