using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombustibleest
{
    public int IdCombest { get; set; }

    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = null!;

    public int StatusCombest { get; set; }

    public int IdPlaza { get; set; }

    public decimal Latpos { get; set; }

    public decimal Lonpos { get; set; }

    public int Preferencia { get; set; }

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual TraficoProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCargassugeridasdet> TraficoCargassugeridasdets { get; set; } = new List<TraficoCargassugeridasdet>();

    public virtual ICollection<TraficoCombustestportramo> TraficoCombustestportramos { get; set; } = new List<TraficoCombustestportramo>();
}
