using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCorteFolio
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdConsec { get; set; }

    public string IdEntSal { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public int? IdFolio { get; set; }

    public int? TipoCorte { get; set; }
}
