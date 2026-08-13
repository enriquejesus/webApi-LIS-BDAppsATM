using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespThermoalarma
{
    public int IdThermoalarma { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public DateTime FechaLectura { get; set; }

    public int Tipo { get; set; }

    public int IdControl { get; set; }

    public int StatusControl { get; set; }

    public int CantidadFaltante { get; set; }

    public int TempLectura { get; set; }

    public int TempPedido { get; set; }

    public int IdAreapedido { get; set; }

    public int IdPedido { get; set; }

    public int? IdThermocomb { get; set; }

    public virtual DespRemolquecontrol IdControlNavigation { get; set; } = null!;

    public virtual DespThermocomb? IdThermocombNavigation { get; set; }
}
