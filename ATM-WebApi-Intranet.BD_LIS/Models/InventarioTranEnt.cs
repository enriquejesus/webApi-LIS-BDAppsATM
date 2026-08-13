using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTranEnt
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdAutorizo { get; set; }

    public string? IdIngreso { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public int? IdAreaOrigen { get; set; }

    public int? IdAlmacenOrigen { get; set; }

    public int? IdValeOrigen { get; set; }

    public string? IdTipo { get; set; }

    public int? IdRecibio { get; set; }

    public string? Observaciones { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumRecibio { get; set; }

    public string? NomRecibio { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaOrigen { get; set; }

    public virtual ICollection<InventarioTranEntDet> InventarioTranEntDets { get; set; } = new List<InventarioTranEntDet>();
}
