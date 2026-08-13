using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoMoOrden
{
    public int IdOrden { get; set; }

    public int IdArea { get; set; }

    public string IdActividad { get; set; } = null!;

    public int IdPersonal { get; set; }

    public int? IdCategoria { get; set; }

    public decimal? Duracion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public decimal? Costo { get; set; }

    public int? Secuencia { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime? FProgInicial { get; set; }

    public DateTime? FProgFinal { get; set; }

    public int? IdDetalleOrden { get; set; }

    public string? IdComponente { get; set; }

    public decimal? HrsExtra { get; set; }

    public decimal Destajo { get; set; }

    public virtual MttoComponente? IdComponenteNavigation { get; set; }
}
