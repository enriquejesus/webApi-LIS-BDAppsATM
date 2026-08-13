using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoUnidadCiclo
{
    public int Id { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdCiclo { get; set; }

    public decimal KhUltServicio { get; set; }

    public decimal KhSigServicio { get; set; }

    public DateTime FechaUltServicio { get; set; }

    public DateTime FechaSigServicio { get; set; }

    public string? IdUltServicio { get; set; }

    public string? IdSigServicio { get; set; }

    public int SecuenciaUlt { get; set; }

    public int SecuenciaSig { get; set; }

    public string? IdTipoServUnidad { get; set; }

    public string? IdTipoServSecundario { get; set; }

    public DateTime FechaSigServTiempo { get; set; }

    public int IdUltHistograma { get; set; }

    public int IdSigHistograma { get; set; }

    public virtual MttoCiclo? IdCicloNavigation { get; set; }

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }
}
