using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifalocaldet
{
    public int IdTarifalocaldet { get; set; }

    public decimal PesoMenorCapturado { get; set; }

    public decimal PesoMayorCapturado { get; set; }

    public int IdUnidadMedidaCapturada { get; set; }

    public decimal PesoMenorBase { get; set; }

    public decimal PesoMayorBase { get; set; }

    public int IdTarifalocal { get; set; }

    public decimal TarifaLocal { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public int IdFormula { get; set; }

    public virtual ConsTarifalocal IdTarifalocalNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaBaseNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaCapturadaNavigation { get; set; } = null!;
}
