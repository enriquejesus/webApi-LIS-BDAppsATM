using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSolicitud
{
    public int IdSolicitud { get; set; }

    public int IdAreaAlmacen { get; set; }

    public int IdAlmacen { get; set; }

    public int IdMecanico { get; set; }

    public DateTime? Fecha { get; set; }

    public int? Status { get; set; }

    public string? Observaciones { get; set; }

    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public int? IdAutorizo { get; set; }

    public DateTime? FechaAutorizo { get; set; }

    public virtual ICollection<InventarioCanastilla> InventarioCanastillas { get; set; } = new List<InventarioCanastilla>();

    public virtual MttoOrden MttoOrden { get; set; } = null!;

    public virtual ICollection<MttoSolicitudDet> MttoSolicitudDets { get; set; } = new List<MttoSolicitudDet>();
}
