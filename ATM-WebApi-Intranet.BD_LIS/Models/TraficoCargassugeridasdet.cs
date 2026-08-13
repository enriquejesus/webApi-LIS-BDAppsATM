using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCargassugeridasdet
{
    public int IdCargasugerida { get; set; }

    public int IdConsecutivo { get; set; }

    public int IdCombest { get; set; }

    public int Litros { get; set; }

    public decimal Monto { get; set; }

    public int Accion { get; set; }

    public virtual TraficoCargassugerida IdCargasugeridaNavigation { get; set; } = null!;

    public virtual TraficoCombustibleest IdCombestNavigation { get; set; } = null!;
}
