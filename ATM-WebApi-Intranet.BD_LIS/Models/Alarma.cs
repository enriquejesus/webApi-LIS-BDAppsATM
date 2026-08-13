using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Alarma
{
    public int IdAlarma { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public byte Tipo { get; set; }

    public virtual ICollection<AlarmaFiltro> AlarmaFiltros { get; set; } = new List<AlarmaFiltro>();

    public virtual ICollection<AlarmaSelect> AlarmaSelects { get; set; } = new List<AlarmaSelect>();

    public virtual ICollection<AlarmaUsuario> AlarmaUsuarios { get; set; } = new List<AlarmaUsuario>();
}
