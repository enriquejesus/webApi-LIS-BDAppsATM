using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSolicitudCompra
{
    public int IdSolicitudCompra { get; set; }

    public int IdAreaAlmacen { get; set; }

    public int IdAlmacen { get; set; }

    public int IdMecanico { get; set; }

    public DateTime Fecha { get; set; }

    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public int IdAutorizo { get; set; }

    public DateTime? FechaAutorizo { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string IdActividad { get; set; } = null!;

    public string IdInsumo { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string? UnidadMedida { get; set; }

    public int Estatus { get; set; }

    public int? IdSolicitud { get; set; }

    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int Renglonsolicitud { get; set; }

    public string? NoLlanta { get; set; }
}
