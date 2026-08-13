using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipoevidencium
{
    public int IdTipoevidencia { get; set; }

    public string Descripcion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual ICollection<DespTipoevidenciaDetalle> DespTipoevidenciaDetalles { get; set; } = new List<DespTipoevidenciaDetalle>();

    public virtual ICollection<DespTipoevidenciaRelacion> DespTipoevidenciaRelacions { get; set; } = new List<DespTipoevidenciaRelacion>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;
}
