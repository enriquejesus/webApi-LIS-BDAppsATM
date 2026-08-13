using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifamaniobrasdet
{
    public int IdTarifamaniobras { get; set; }

    public decimal PesoMenorCapturado { get; set; }

    public decimal PesoMayorCapturado { get; set; }

    public int IdUnidadMedidaCapturada { get; set; }

    public decimal PesoMenorBase { get; set; }

    public decimal PesoMayorBase { get; set; }

    public int IdTarifa { get; set; }

    public decimal TarifaManiobras { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public int TipoManiobra { get; set; }

    public int IdFormula { get; set; }

    public virtual ConsTarifa IdTarifaNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaBaseNavigation { get; set; } = null!;
}
