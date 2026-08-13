using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViajeTiposervicio
{
    public int IdTipoServicio { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdServicio { get; set; }

    public int IdSeguimiento { get; set; }

    public string DescSeguimiento { get; set; } = null!;

    public int IdOperador { get; set; }

    public virtual DespSeguimiento IdSeguimientoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoConveniosRelacion> TraficoConveniosRelacions { get; set; } = new List<TraficoConveniosRelacion>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();
}
