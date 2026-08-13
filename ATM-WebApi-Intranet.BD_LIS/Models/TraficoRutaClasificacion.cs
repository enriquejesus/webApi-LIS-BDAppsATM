using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaClasificacion
{
    public int IdClasificacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<TraficoRutum> TraficoRuta { get; set; } = new List<TraficoRutum>();
}
