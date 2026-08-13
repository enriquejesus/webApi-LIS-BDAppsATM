using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConveniosRelacion
{
    public int IdRelacion { get; set; }

    public int IdAreaActual { get; set; }

    public int IdClienteActual { get; set; }

    public int IdConvenioActual { get; set; }

    public int IdTipoServicio { get; set; }

    public int IdRuta { get; set; }

    public int IdAreaDestino { get; set; }

    public int IdClienteDestino { get; set; }

    public int IdConvenioDestino { get; set; }

    public int IdSerieguia { get; set; }

    public string DescAreaDestino { get; set; } = null!;

    public string NombreClienteDestino { get; set; } = null!;

    public string DescConvenioDestino { get; set; } = null!;

    public string NumSerie { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoSerieGuium IdSerieguiaNavigation { get; set; } = null!;

    public virtual TraficoViajeTiposervicio IdTipoServicioNavigation { get; set; } = null!;
}
