using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAlmacenKitsInsumosDet
{
    public int IdUnico { get; set; }

    public int IdKit { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual InventarioAlmacenKitsInsumo IdKitNavigation { get; set; } = null!;
}
