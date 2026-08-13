using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFormatoconsultaremolquesdet
{
    public int IdFormato { get; set; }

    public int Consecutivo { get; set; }

    public int IdCampo { get; set; }

    public string Etiqueta { get; set; } = null!;

    public int Orden { get; set; }

    public int TipoCampo { get; set; }

    public int IdStatusRem { get; set; }

    public string Formatofechastatus { get; set; } = null!;

    public int Anchocolumna { get; set; }

    public virtual DespFormatoconsultaremolquesCampo IdCampoNavigation { get; set; } = null!;

    public virtual DespFormatoconsultaremolque IdFormatoNavigation { get; set; } = null!;

    public virtual DespStatusRemolque IdStatusRemNavigation { get; set; } = null!;
}
