using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsumoDev
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int? IdValeSalida { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdAutorizo { get; set; }

    public string? Observaciones { get; set; }

    public int? EdoDoc { get; set; }

    public int? IdRecibio { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? IdIngreso { get; set; }

    public int? Consideraconsulta { get; set; }

    public int? Devtotal { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<InventarioConsumoDetDev> InventarioConsumoDetDevs { get; set; } = new List<InventarioConsumoDetDev>();
}
