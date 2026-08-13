using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClasificaDoc
{
    public int IdClasificacionDoc { get; set; }

    public string DescClasificacion { get; set; } = null!;

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();
}
