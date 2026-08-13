using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsArea
{
    public int IdArea { get; set; }

    public int IdAreaOrigenforaneo { get; set; }

    public int IdPlaza { get; set; }

    public int IdSerie { get; set; }

    public string Aliassucursal { get; set; } = null!;

    public int IdAreaguia { get; set; }

    public string Sucursalvirtual { get; set; } = null!;

    public string DefaultRecentrega { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaOrigenforaneoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual TraficoSerieGuium IdSerieNavigation { get; set; } = null!;
}
