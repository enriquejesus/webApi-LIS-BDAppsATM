using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentasigRenglon
{
    public int IdRentasig { get; set; }

    public int Consecutivo { get; set; }

    public int? IdArea { get; set; }

    public int? IdLinea { get; set; }

    public string? NumLinea { get; set; }

    public string IdRemolque { get; set; } = null!;

    public int Estado { get; set; }

    public int? IdRentadocinicial { get; set; }

    public int? IdRentadocasignacion { get; set; }

    public virtual TercerosRentasig IdRentasigNavigation { get; set; } = null!;
}
