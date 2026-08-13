using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTransferdev
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdValesalida { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdRecibio { get; set; }

    public int? IdEntrego { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public int? IdIngreso { get; set; }

    public string? IdTipo { get; set; }

    public string? Observaciones { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<InventarioTransferdevd> InventarioTransferdevds { get; set; } = new List<InventarioTransferdevd>();
}
