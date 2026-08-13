using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRazonReparacion
{
    public int IdRazon { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Preventivo { get; set; }

    public string? Segmento { get; set; }

    public string? Segmento2 { get; set; }

    public int HorasRazon { get; set; }

    public int IdTipoOperacion { get; set; }

    public virtual ICollection<MttoEntradum> MttoEntrada { get; set; } = new List<MttoEntradum>();

    public virtual ICollection<MttoOrden> MttoOrdens { get; set; } = new List<MttoOrden>();

    public virtual ICollection<MttoRecepcion> MttoRecepcions { get; set; } = new List<MttoRecepcion>();
}
