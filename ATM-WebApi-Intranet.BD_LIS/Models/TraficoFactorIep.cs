using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFactorIep
{
    public int IdFactor { get; set; }

    public decimal Factor { get; set; }

    public string Descripcion { get; set; } = null!;

    public short AnioAplica { get; set; }

    public byte MesAplica { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? UsuarioIngreso { get; set; }

    public virtual SeguridadUsuario? UsuarioIngresoNavigation { get; set; }
}
