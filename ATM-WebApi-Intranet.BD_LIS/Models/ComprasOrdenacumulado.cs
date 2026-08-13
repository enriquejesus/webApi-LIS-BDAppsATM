using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenacumulado
{
    public int IdRazon { get; set; }

    public int IdProveedor { get; set; }

    public int IdLocalidad { get; set; }

    public int Mes { get; set; }

    public decimal? Acumulado { get; set; }

    public int IdArea { get; set; }

    public decimal? Acumconimpuesto { get; set; }

    public decimal? Acumcolocado { get; set; }

    public decimal? Acumcancelado { get; set; }

    public decimal? Acumalmacen { get; set; }

    public decimal? Acumdevolucion { get; set; }
}
