using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifalocal
{
    public int IdTarifalocal { get; set; }

    public int IdAreaSucursal { get; set; }

    public int IdZonalocal { get; set; }

    public int TipoTarifa { get; set; }

    public int IdTarifa { get; set; }

    public virtual ICollection<ConsTarifalocaldet> ConsTarifalocaldets { get; set; } = new List<ConsTarifalocaldet>();

    public virtual GeneralArea IdAreaSucursalNavigation { get; set; } = null!;

    public virtual ConsTarifa IdTarifaNavigation { get; set; } = null!;

    public virtual ConsZonalocal IdZonalocalNavigation { get; set; } = null!;
}
