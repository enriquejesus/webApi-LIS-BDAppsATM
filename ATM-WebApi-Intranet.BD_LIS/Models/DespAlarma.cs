using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAlarma
{
    public int IdAlarma { get; set; }

    public DateTime Fecha { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Mensaje { get; set; }

    public string Status { get; set; } = null!;

    public string? IdUnidad { get; set; }

    public int? IdAreaUnidad { get; set; }

    public int? IdMensaje { get; set; }

    public int? IdAreaViaje { get; set; }

    public int? NoViaje { get; set; }

    public int LocalForaneo { get; set; }

    public int IdClasificacion { get; set; }

    public virtual DespAlarmasClasificacion IdClasificacionNavigation { get; set; } = null!;
}
