using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class CatTiposFalla
{
    public int IdFalla { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<InspeccionDetalleFalla> InspeccionDetalleFallas { get; set; } = new List<InspeccionDetalleFalla>();
}
