using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneodet
{
    public int IdTarifafordet { get; set; }

    public decimal PesoMenorCapturado { get; set; }

    public decimal PesoMayorCapturado { get; set; }

    public decimal PesoMenorBase { get; set; }

    public decimal PesoMayorBase { get; set; }

    public int IdUnidadMedidaCapturada { get; set; }

    public int IdTarifaforaneo { get; set; }

    public decimal TarifaForaneo { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public int IdFormula { get; set; }

    public int IdGrupoplazas { get; set; }

    public virtual ICollection<ConsTarifaforaneodetProducto> ConsTarifaforaneodetProductos { get; set; } = new List<ConsTarifaforaneodetProducto>();

    public virtual ConsTarifaforaneo IdTarifaforaneoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaBaseNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaCapturadaNavigation { get; set; } = null!;
}
