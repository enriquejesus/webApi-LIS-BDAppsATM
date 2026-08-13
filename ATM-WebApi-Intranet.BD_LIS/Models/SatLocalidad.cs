using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatLocalidad
{
    public int IdLocalidad { get; set; }

    public string ClaveLocalidad { get; set; } = null!;

    public string ClaveEstado { get; set; } = null!;

    public string DescripcionLocalidad { get; set; } = null!;

    public string EstatusLocalidad { get; set; } = null!;

    public virtual ICollection<DespLinea> DespLineas { get; set; } = new List<DespLinea>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<TercerosOperadore> TercerosOperadores { get; set; } = new List<TercerosOperadore>();

    public virtual ICollection<TercerosTercero> TercerosTerceros { get; set; } = new List<TercerosTercero>();

    public virtual ICollection<TraficoClienteNotificado> TraficoClienteNotificados { get; set; } = new List<TraficoClienteNotificado>();
}
