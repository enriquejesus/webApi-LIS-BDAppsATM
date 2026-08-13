using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisAgrupadorTipoPoliza
{
    public int IdSubtipoPoliza { get; set; }

    public int IdModulo { get; set; }

    public int IdAgrupador { get; set; }

    public string NombreOpcion { get; set; } = null!;

    public int IdTipoPoliza { get; set; }

    public virtual ContConfigcontableAgrupador IdAgrupadorNavigation { get; set; } = null!;

    public virtual ContModulo IdModuloNavigation { get; set; } = null!;

    public virtual LisTipoPoliza IdTipoPolizaNavigation { get; set; } = null!;

    public virtual ICollection<LisAgrupadorOpcionMenu> LisAgrupadorOpcionMenus { get; set; } = new List<LisAgrupadorOpcionMenu>();
}
