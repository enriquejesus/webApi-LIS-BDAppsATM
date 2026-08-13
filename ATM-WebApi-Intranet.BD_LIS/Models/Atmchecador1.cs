using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Atmchecador1
{
    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public DateTime Fechach { get; set; }

    public string Tipo { get; set; } = null!;
}
