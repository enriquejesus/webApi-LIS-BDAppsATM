using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTiposegdet
{
    public int IdTipoSeg { get; set; }

    public string DuracionAviso { get; set; } = null!;

    public string DuracionMaxima { get; set; } = null!;

    public string SiguienteId { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string ColorAviso { get; set; } = null!;

    public string ColorMaxima { get; set; } = null!;

    public string Ciclo { get; set; } = null!;

    public int IdStatusviaje { get; set; }

    public int DuracionAvisoMinutos { get; set; }

    public int DuracionMaximaMinutos { get; set; }

    public string? CodigoStatusEdi { get; set; }

    public virtual ICollection<DespTiposegdetAccion> DespTiposegdetAccions { get; set; } = new List<DespTiposegdetAccion>();

    public virtual ICollection<DespTiposegdetEjecutor> DespTiposegdetEjecutors { get; set; } = new List<DespTiposegdetEjecutor>();

    public virtual DespStatusviaje IdStatusviajeNavigation { get; set; } = null!;

    public virtual DespTiposeg IdTipoSegNavigation { get; set; } = null!;
}
