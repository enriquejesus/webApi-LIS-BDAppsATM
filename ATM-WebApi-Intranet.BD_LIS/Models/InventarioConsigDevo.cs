using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsigDevo
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdAutorizo { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? Observaciones { get; set; }

    public string? IdIngreso { get; set; }

    public string? ProvName { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumProveedor { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<InventarioConsigDevoD> InventarioConsigDevoDs { get; set; } = new List<InventarioConsigDevoD>();
}
