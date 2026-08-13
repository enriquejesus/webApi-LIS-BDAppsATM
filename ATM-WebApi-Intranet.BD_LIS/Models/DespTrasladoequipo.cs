using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTrasladoequipo
{
    public int IdTraslado { get; set; }

    public int IdAsignacion { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int Estatus { get; set; }

    public virtual ICollection<DespTrasladoequipodet> DespTrasladoequipodets { get; set; } = new List<DespTrasladoequipodet>();

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;
}
