using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalClasificacionpunto
{
    public int IdClasificacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<TlocalPuentesPuntosintere> TlocalPuentesPuntosinteres { get; set; } = new List<TlocalPuentesPuntosintere>();

    public virtual ICollection<TlocalTiposegdetEjecutor> TlocalTiposegdetEjecutors { get; set; } = new List<TlocalTiposegdetEjecutor>();
}
