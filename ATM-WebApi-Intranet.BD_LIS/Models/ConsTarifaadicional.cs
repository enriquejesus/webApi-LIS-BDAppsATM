using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaadicional
{
    public int IdAdicional { get; set; }

    public int IdTarifa { get; set; }

    public int IdAreaOrigen { get; set; }

    public int IdAreaDestino { get; set; }

    public decimal PesoMenorCapturado { get; set; }

    public decimal PesoMayorCapturado { get; set; }

    public int IdFormula { get; set; }

    public decimal TarifaAdicional { get; set; }

    public decimal PesoMenorBase { get; set; }

    public decimal PesoMayorBase { get; set; }

    public int IdUnidadMedidaCapturada { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public int TipoValuacion { get; set; }

    public virtual GeneralArea IdAreaDestinoNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaOrigenNavigation { get; set; } = null!;

    public virtual GeneralFormula IdFormulaNavigation { get; set; } = null!;

    public virtual ConsTarifa IdTarifaNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaBaseNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaCapturadaNavigation { get; set; } = null!;
}
