using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTiposegdet
{
    public int IdTipoSeg { get; set; }

    public int IdStatus { get; set; }

    public string DuracionMaxima { get; set; } = null!;

    public string DuracionAviso { get; set; } = null!;

    public string SiguienteId { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string ColorAviso { get; set; } = null!;

    public string ColorMaxima { get; set; } = null!;

    public string Ciclo { get; set; } = null!;

    public virtual TlocalStatusmov IdStatusNavigation { get; set; } = null!;

    public virtual TlocalTiposeg IdTipoSegNavigation { get; set; } = null!;

    public virtual ICollection<TlocalTiposegdetAccion> TlocalTiposegdetAccions { get; set; } = new List<TlocalTiposegdetAccion>();

    public virtual ICollection<TlocalTiposegdetEjecutor> TlocalTiposegdetEjecutors { get; set; } = new List<TlocalTiposegdetEjecutor>();
}
