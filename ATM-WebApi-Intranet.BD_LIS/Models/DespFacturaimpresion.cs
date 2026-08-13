using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFacturaimpresion
{
    public int IdFactimp { get; set; }

    public int IdFormato { get; set; }

    public int IdSerieguia { get; set; }

    public virtual FormatoImpresion IdFormatoNavigation { get; set; } = null!;

    public virtual TraficoSerieGuium IdSerieguiaNavigation { get; set; } = null!;
}
