using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContenedore
{
    public string IdContenedor { get; set; } = null!;

    public string NoSerie { get; set; } = null!;

    public int? IdLinea { get; set; }

    public int? IdAreaPedido { get; set; }

    public int? IdPedido { get; set; }

    public decimal MedidaPies { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidoIdContenedor1Navigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdContenedor1bNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsalIdContenedor1Navigations { get; set; } = new List<DespRegistroEntsal>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsalIdContenedor1bNavigations { get; set; } = new List<DespRegistroEntsal>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsalIdContenedor2Navigations { get; set; } = new List<DespRegistroEntsal>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsalIdContenedor2bNavigations { get; set; } = new List<DespRegistroEntsal>();
}
