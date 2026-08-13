using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlmacenRegEvalProveedor
{
    public int IdRegistro { get; set; }

    public int? IdAlmacen { get; set; }

    public int? IdVale { get; set; }

    public int? IdArea { get; set; }

    public int IdProveedor { get; set; }

    public int PuntosAcumulados { get; set; }

    public decimal PorcentajeEval { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaModifico { get; set; }

    public string? IdModifico { get; set; }

    public virtual ICollection<AlmacenRegEvalProveedorDet> AlmacenRegEvalProveedorDets { get; set; } = new List<AlmacenRegEvalProveedorDet>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual ComprasProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual InventarioRecepcion? InventarioRecepcion { get; set; }
}
