using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaPerfil
{
    public int IdPerfil { get; set; }

    public string Descripcion { get; set; } = null!;

    public int MajorRoads { get; set; }

    public int RapidaCorta { get; set; }

    public virtual ICollection<TraficoRutum> TraficoRuta { get; set; } = new List<TraficoRutum>();
}
