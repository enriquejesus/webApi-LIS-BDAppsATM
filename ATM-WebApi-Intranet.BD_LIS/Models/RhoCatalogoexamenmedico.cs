using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCatalogoexamenmedico
{
    public int IdCatalogoexamen { get; set; }

    public int IdTipoexamen { get; set; }

    public string Descripcion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual RhoTipoexamenmedico IdTipoexamenNavigation { get; set; } = null!;

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicos { get; set; } = new List<RhoExamenmedico>();
}
