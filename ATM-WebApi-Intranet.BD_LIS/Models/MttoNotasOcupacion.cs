using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoNotasOcupacion
{
    public int IdNota { get; set; }

    public int? IdOrden { get; set; }

    public int? IdArea { get; set; }

    public int? IdRecepcion { get; set; }

    public int NumeroNota { get; set; }

    public string Observacion { get; set; } = null!;

    public virtual MttoRecepcion? IdRecepcionNavigation { get; set; }

    public virtual MttoOrden? MttoOrden { get; set; }
}
