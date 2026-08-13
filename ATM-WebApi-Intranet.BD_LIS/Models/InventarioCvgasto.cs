using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCvgasto
{
    public int IdArea { get; set; }

    public int IdFolio { get; set; }

    public DateTime Fecha { get; set; }

    public int IdAutorizo { get; set; }

    public int EdoDoc { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string? Obs { get; set; }

    public virtual ICollection<InventarioCvgastosdetalle> InventarioCvgastosdetalles { get; set; } = new List<InventarioCvgastosdetalle>();
}
