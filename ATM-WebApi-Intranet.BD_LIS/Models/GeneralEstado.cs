using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralEstado
{
    public int IdGenestado { get; set; }

    public string Clave { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Pais { get; set; }

    public int? IdPais { get; set; }

    public string? ClaveEdoSat { get; set; }

    public string? ClaveEdoSat40 { get; set; }

    public virtual ICollection<DespLinea> DespLineas { get; set; } = new List<DespLinea>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual GeneralPai? IdPaisNavigation { get; set; }

    public virtual ICollection<TercerosOperadore> TercerosOperadores { get; set; } = new List<TercerosOperadore>();

    public virtual ICollection<TercerosTercero> TercerosTerceros { get; set; } = new List<TercerosTercero>();

    public virtual ICollection<TraficoClienteNotificado> TraficoClienteNotificados { get; set; } = new List<TraficoClienteNotificado>();
}
