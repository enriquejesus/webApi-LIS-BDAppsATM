using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentascalculo
{
    public int IdCuenta { get; set; }

    public int IdClasificacion { get; set; }

    public int IngEgr { get; set; }

    public int Ietu { get; set; }

    public int IdConfigcuenta { get; set; }
}
