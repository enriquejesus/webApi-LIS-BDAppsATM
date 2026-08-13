using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMacro
{
    public int Id { get; set; }

    public string Tipo { get; set; } = null!;

    public string ClaveMacro { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Clasificacion { get; set; } = null!;

    public string StatusMacro { get; set; } = null!;

    public string ClaveMacro2 { get; set; } = null!;

    public int ValidaViaje { get; set; }

    public virtual ICollection<DespMacrosCampo> DespMacrosCampos { get; set; } = new List<DespMacrosCampo>();

    public virtual ICollection<DespMacrosClave> DespMacrosClaves { get; set; } = new List<DespMacrosClave>();

    public virtual ICollection<DespTiposegdetEjecutor> DespTiposegdetEjecutors { get; set; } = new List<DespTiposegdetEjecutor>();

    public virtual ICollection<TlocalTiposegdetEjecutor> TlocalTiposegdetEjecutors { get; set; } = new List<TlocalTiposegdetEjecutor>();
}
