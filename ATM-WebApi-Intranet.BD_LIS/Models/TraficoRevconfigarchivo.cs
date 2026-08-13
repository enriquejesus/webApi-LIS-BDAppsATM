using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRevconfigarchivo
{
    public int IdConfig { get; set; }

    public string NombreConfig { get; set; } = null!;

    public string Path { get; set; } = null!;

    public string PathDest { get; set; } = null!;

    public string Extension { get; set; } = null!;

    public string Extensionsalida { get; set; } = null!;

    public int IdFraccion { get; set; }

    public string DamTabla { get; set; } = null!;

    public virtual ICollection<TraficoRevconfigarchivoDet> TraficoRevconfigarchivoDets { get; set; } = new List<TraficoRevconfigarchivoDet>();
}
